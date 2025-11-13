using Dapper;
using System.ComponentModel.DataAnnotations.Schema;

namespace Application.Mapping
{
    public class ColumnAttributeTypeMapper<T>() : FallbackTypeMapper(new SqlMapper.ITypeMap[]
    {
        new CustomPropertyTypeMap(typeof(T), (type, columnName) =>
            type.GetProperties()
                .FirstOrDefault(prop =>
                    prop.GetCustomAttributes(false)
                        .OfType<ColumnAttribute>()
                        .Any(attr => attr.Name == columnName)
                )!
        ),
        new DefaultTypeMap(typeof(T))
    });
}
