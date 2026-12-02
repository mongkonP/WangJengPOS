using System.Globalization;
using System.Reflection;
using TORServices.WinForms;

namespace WangJengPOS.DeskTop;

internal sealed class EntityServiceOperations<TEntity, TId>
    where TEntity : class
{
    internal EntityServiceOperations(
        Func<List<TEntity>> getAll,
        Func<TId, TEntity?> getById,
        Func<TEntity, TId> insert,
        Action<TEntity> update,
        Action<TId> delete)
    {
        GetAll = getAll ?? throw new ArgumentNullException(nameof(getAll));
        GetById = getById ?? throw new ArgumentNullException(nameof(getById));
        Insert = insert ?? throw new ArgumentNullException(nameof(insert));
        Update = update ?? throw new ArgumentNullException(nameof(update));
        Delete = delete ?? throw new ArgumentNullException(nameof(delete));
    }

    internal Func<List<TEntity>> GetAll { get; }
    internal Func<TId, TEntity?> GetById { get; }
    internal Func<TEntity, TId> Insert { get; }
    internal Action<TEntity> Update { get; }
    internal Action<TId> Delete { get; }
}

internal static class EntityFormSupport
{
    internal static PropertyInfo[] GetScalarProperties(Type entityType) =>
        entityType.GetProperties(BindingFlags.Instance | BindingFlags.Public)
            .Where(property =>
                property.CanRead &&
                property.CanWrite &&
                property.GetIndexParameters().Length == 0 &&
                IsScalar(property.PropertyType) &&
                property.PropertyType != typeof(byte[]))
            .OrderBy(property => property.MetadataToken)
            .ToArray();

    private static bool IsScalar(Type type)
    {
        type = Nullable.GetUnderlyingType(type) ?? type;

        return type.IsPrimitive ||
               type.IsEnum ||
               type == typeof(string) ||
               type == typeof(decimal) ||
               type == typeof(DateTime) ||
               type == typeof(DateTimeOffset) ||
               type == typeof(Guid);
    }

    internal static void ConfigureGrid(DataGridView grid, Type entityType)
    {
        grid.AutoGenerateColumns = false;
        grid.Columns.Clear();

        foreach (var property in GetScalarProperties(entityType)
                     .Where(property => property.Name != "PasswordHash"))
        {
            grid.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = property.Name,
                DataPropertyName = property.Name,
                HeaderText = property.Name,
                ReadOnly = true,
                SortMode = DataGridViewColumnSortMode.Automatic
            });
        }
    }

    internal static IReadOnlyList<TEntity> Filter<TEntity>(
        IEnumerable<TEntity> rows,
        string searchText)
    {
        if (string.IsNullOrWhiteSpace(searchText))
        {
            return rows.ToList();
        }

        var properties = GetScalarProperties(typeof(TEntity))
            .Where(property => property.Name != "PasswordHash");
        return rows.Where(row => properties.Any(property =>
        {
            var value = property.GetValue(row);
            return value is not null &&
                   Convert.ToString(value, CultureInfo.CurrentCulture)!
                       .Contains(searchText, StringComparison.CurrentCultureIgnoreCase);
        })).ToList();
    }
}

internal sealed class EntityGridController<TEntity, TId>
    where TEntity : class
{
    private readonly EntityServiceOperations<TEntity, TId> _operations;
    private readonly Func<TEntity, TId> _getId;
    private readonly Func<TEntity?, Form> _createDetailForm;
    private readonly bool _readOnly;
    private List<TEntity> _rows = [];

    internal EntityGridController(
        EntityServiceOperations<TEntity, TId> operations,
        Func<TEntity, TId> getId,
        Func<TEntity?, Form> createDetailForm,
        bool readOnly)
    {
        _operations = operations ?? throw new ArgumentNullException(nameof(operations));
        _getId = getId ?? throw new ArgumentNullException(nameof(getId));
        _createDetailForm = createDetailForm ?? throw new ArgumentNullException(nameof(createDetailForm));
        _readOnly = readOnly;
    }

    internal bool IsReadOnly => _readOnly;

    internal IReadOnlyList<TEntity> Load()
    {
        _rows = _operations.GetAll();
        return _rows;
    }

    internal IReadOnlyList<TEntity> Search(string searchText) =>
        EntityFormSupport.Filter(_rows, searchText);

    internal void Add(IWin32Window owner)
    {
        if (_readOnly)
        {
            return;
        }

        RunOperation(() =>
        {
            using var form = _createDetailForm(null);
            form.ShowDialog(owner);
        });
    }

    internal void Edit(DataGridView grid, IWin32Window owner)
    {
        if (_readOnly || GetSelectedEntity(grid) is not { } entity)
        {
            return;
        }

        RunOperation(() =>
        {
            using var form = _createDetailForm(entity);
            form.ShowDialog(owner);
        });
    }

    internal void Delete(DataGridView grid, IWin32Window owner)
    {
        if (_readOnly || GetSelectedEntity(grid) is not { } entity)
        {
            return;
        }

        if (MessageBox.Show(
                owner,
                "ลบรายการที่เลือกหรือไม่?",
                "ยืนยันการลบ",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning) != DialogResult.Yes)
        {
            return;
        }

        RunOperation(() => _operations.Delete(_getId(entity)));
    }

    private static TEntity? GetSelectedEntity(DataGridView grid) =>
        grid.CurrentRow?.DataBoundItem as TEntity;

    private static void RunOperation(Action operation)
    {
        try
        {
            operation();
        }
        catch (Exception exception)
        {
            MessageBox.Show(
                exception.Message,
                "ทำรายการไม่สำเร็จ",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }
}

internal sealed class EntityDetailEditor<TEntity, TId>
    where TEntity : class, new()
{
    private readonly EntityServiceOperations<TEntity, TId> _operations;
    private readonly TEntity _entity;
    private readonly bool _isNew;
    private readonly bool _readOnly;
    private readonly HashSet<string> _keyProperties;
    private readonly Dictionary<PropertyInfo, TextBox> _fields = [];

    internal EntityDetailEditor(
        EntityServiceOperations<TEntity, TId> operations,
        TEntity? entity,
        IEnumerable<string> keyProperties,
        bool readOnly)
    {
        _operations = operations ?? throw new ArgumentNullException(nameof(operations));
        _isNew = entity is null;
        _entity = entity ?? new TEntity();
        _keyProperties = keyProperties.ToHashSet(StringComparer.Ordinal);
        _readOnly = readOnly;
    }

    internal void Initialize(frmDatagrid_Detail form, string title)
    {
        form.Text = title;
        form.frmName.Text = title;
        form.panel2.Dock = DockStyle.Fill;
        form.cmdSave.Enabled = !_readOnly;

        var fieldsPanel = new TableLayoutPanel
        {
            AutoScroll = true,
            ColumnCount = 2,
            Dock = DockStyle.Fill,
            Padding = new Padding(12, 48, 12, 12),
            RowCount = 0
        };
        fieldsPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35));
        fieldsPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 65));
        form.panel2.Controls.Add(fieldsPanel);
        form.frmName.BringToFront();

        foreach (var property in EntityFormSupport.GetScalarProperties(typeof(TEntity)))
        {
            if (property.Name == "PasswordHash")
            {
                continue;
            }

            var generatedKey = _isNew &&
                               property.Name == $"{typeof(TEntity).Name}Id" &&
                               (property.PropertyType == typeof(int) || property.PropertyType == typeof(long));
            if (generatedKey)
            {
                continue;
            }

            var label = new Label
            {
                AutoSize = true,
                Anchor = AnchorStyles.Left,
                Text = property.Name
            };
            var textBox = new TextBox
            {
                Anchor = AnchorStyles.Left | AnchorStyles.Right,
                Dock = DockStyle.Fill,
                ReadOnly = _readOnly || (!_isNew && _keyProperties.Contains(property.Name)) ||
                           IsAuditProperty(property.Name),
                Text = Convert.ToString(property.GetValue(_entity), CultureInfo.CurrentCulture) ?? string.Empty
            };

            var row = fieldsPanel.RowCount;
            fieldsPanel.RowCount++;
            fieldsPanel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            fieldsPanel.Controls.Add(label, 0, row);
            fieldsPanel.Controls.Add(textBox, 1, row);
            _fields.Add(property, textBox);
        }
    }

    internal void Save(frmDatagrid_Detail form)
    {
        if (_readOnly)
        {
            return;
        }

        try
        {
            foreach (var (property, textBox) in _fields)
            {
                if (textBox.ReadOnly)
                {
                    continue;
                }

                property.SetValue(_entity, ParseValue(property.PropertyType, textBox.Text, property.Name));
            }

            if (_isNew)
            {
                _operations.Insert(_entity);
            }
            else
            {
                _operations.Update(_entity);
            }

            form.DialogResult = DialogResult.OK;
            form.Close();
        }
        catch (Exception exception)
        {
            MessageBox.Show(
                form,
                exception.Message,
                "บันทึกข้อมูลไม่สำเร็จ",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }

    private static bool IsAuditProperty(string name) =>
        name is "CreatedAt" or "CreatedByUserId" or "UpdatedAt" or "UpdatedByUserId";

    private static object? ParseValue(Type propertyType, string text, string propertyName)
    {
        var targetType = Nullable.GetUnderlyingType(propertyType);
        var valueType = targetType ?? propertyType;

        if (string.IsNullOrWhiteSpace(text) && targetType is not null)
        {
            return null;
        }

        if (valueType == typeof(string))
        {
            return text;
        }

        if (valueType == typeof(bool))
        {
            return bool.Parse(text);
        }

        if (valueType == typeof(Guid))
        {
            return Guid.Parse(text);
        }

        if (valueType == typeof(DateTime))
        {
            return DateTime.Parse(text, CultureInfo.CurrentCulture);
        }

        if (valueType == typeof(DateTimeOffset))
        {
            return DateTimeOffset.Parse(text, CultureInfo.CurrentCulture);
        }

        if (valueType.IsEnum)
        {
            return Enum.Parse(valueType, text, ignoreCase: true);
        }

        try
        {
            return Convert.ChangeType(text, valueType, CultureInfo.CurrentCulture);
        }
        catch (Exception exception) when (exception is FormatException or InvalidCastException or OverflowException)
        {
            throw new FormatException($"ค่า '{propertyName}' ไม่ถูกต้อง: {exception.Message}", exception);
        }
    }
}
