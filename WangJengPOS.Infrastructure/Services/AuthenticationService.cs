using WangJengPOS.Infrastructure.Models;

namespace WangJengPOS.Infrastructure.Services;

public sealed class AuthenticationService
{
    private const string DefaultAdministratorUserName = "admin";
    private const string DefaultAdministratorPassword = "1311";
    private const string DefaultAdministratorEmployeeCode = "EMP-ADMIN";
    private const string AdministratorRoleCode = "POS_ADMIN";

    private readonly UserService _users;
    private readonly EmployeeService _employees;
    private readonly RoleService _roles;
    private readonly UserRoleService _userRoles;

    public AuthenticationService(
        UserService users,
        EmployeeService employees,
        RoleService roles,
        UserRoleService userRoles)
    {
        _users = users ?? throw new ArgumentNullException(nameof(users));
        _employees = employees ?? throw new ArgumentNullException(nameof(employees));
        _roles = roles ?? throw new ArgumentNullException(nameof(roles));
        _userRoles = userRoles ?? throw new ArgumentNullException(nameof(userRoles));
    }

    public void EnsureDefaultAdministrator()
    {
        User? administrator;
        Role? administratorRole;

        try
        {
            administrator = _users.GetByUserName(DefaultAdministratorUserName);
            administratorRole = _roles.GetByRoleCode(AdministratorRoleCode);
        }
        catch (Exception exception)
        {
            throw new InvalidOperationException(
                "ไม่สามารถเชื่อมต่อหรืออ่านข้อมูลผู้ดูแลระบบจากฐานข้อมูล WangJengPOSDB ได้",
                exception);
        }

        if (administratorRole is null)
        {
            throw new InvalidOperationException(
                $"ไม่พบ Role '{AdministratorRoleCode}' ในฐานข้อมูล กรุณารัน 02_SeedSampleData.sql ก่อน");
        }

        if (!administratorRole.IsActive)
        {
            throw new InvalidOperationException(
                $"Role '{AdministratorRoleCode}' ถูกปิดใช้งาน จึงไม่สามารถเตรียมบัญชีผู้ดูแลระบบได้");
        }

        if (administrator is null)
        {
            var employee = EnsureAdministratorEmployee();
            administrator = new User
            {
                EmployeeId = employee.EmployeeId,
                UserName = DefaultAdministratorUserName,
                PasswordHash = PasswordService.Hash(DefaultAdministratorPassword),
                IsActive = true,
                MustChangePassword = true,
                PasswordChangedAt = DateTime.UtcNow
            };
            administrator.UserId = _users.Insert(administrator);
        }
        else if (HasPlaceholderPassword(administrator.PasswordHash))
        {
            administrator.PasswordHash = PasswordService.Hash(DefaultAdministratorPassword);
            administrator.MustChangePassword = true;
            administrator.PasswordChangedAt = DateTime.UtcNow;
            administrator.UpdatedAt = DateTime.UtcNow;
            _users.Update(administrator);
        }

        if (_userRoles.GetById((administrator.UserId, administratorRole.RoleId)) is null)
        {
            _userRoles.Insert(new UserRole
            {
                UserId = administrator.UserId,
                RoleId = administratorRole.RoleId,
                AssignedAt = DateTime.UtcNow
            });
        }
    }

    public User? Authenticate(string userName, string password)
    {
        if (string.IsNullOrWhiteSpace(userName) || string.IsNullOrEmpty(password))
        {
            return null;
        }

        var user = _users.GetByUserName(userName);
        return user is { IsActive: true } && PasswordService.Verify(password, user.PasswordHash)
            ? user
            : null;
    }

    private Employee EnsureAdministratorEmployee()
    {
        var employee = _employees.GetByEmployeeCode(DefaultAdministratorEmployeeCode);
        if (employee is null)
        {
            employee = new Employee
            {
                EmployeeCode = DefaultAdministratorEmployeeCode,
                FirstName = "System",
                LastName = "Administrator",
                IsActive = true
            };
            employee.EmployeeId = _employees.Insert(employee);
        }
        else
        {
            var assignedUser = _users.GetByEmployeeId(employee.EmployeeId);
            if (assignedUser is not null)
            {
                throw new InvalidOperationException(
                    $"พนักงานรหัส '{DefaultAdministratorEmployeeCode}' ถูกผูกกับบัญชีผู้ใช้อื่นแล้ว");
            }
        }

        if (!employee.IsActive)
        {
            throw new InvalidOperationException(
                $"พนักงานรหัส '{DefaultAdministratorEmployeeCode}' ถูกปิดใช้งาน");
        }

        return employee;
    }

    private static bool HasPlaceholderPassword(string? passwordHash) =>
        string.IsNullOrWhiteSpace(passwordHash) ||
        passwordHash.StartsWith("REPLACE_WITH_", StringComparison.Ordinal) ||
        passwordHash.StartsWith("AQAAAAEAACcQAAAAEN...", StringComparison.Ordinal);
}
