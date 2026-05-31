/*************************************************************
 *
 *  Copyright    : © VEXIT 2025, www.vexit.com
 *  Author       : Vex Tatarevic
 *  Date Created : 2025-11-18
 *  Date Updated :
 *
 ************************************************************/

using System.Collections.Concurrent;
using Vexit.Common.Extensions.StringExtensions;

namespace Vexit.Common.BaseClasses;

/// <summary>
/// Base class for creating "smart enum" classes that wrap real enums <br/>
/// but also expose a canonical string representation and helper methods.<br/>
/// Instances are auto-generated from enum values in the static constructor.
/// </summary>
public class SmartEnumBase<TEnum, TDerived>
    where TEnum : struct, Enum
    where TDerived : SmartEnumBase<TEnum, TDerived>
{
    private static readonly ConcurrentDictionary<TEnum, TDerived> ByEnum = new();
    private static readonly ConcurrentDictionary<string, TDerived> ByName = new(StringComparer.OrdinalIgnoreCase);

    /// <summary>
    /// Static constructor that auto-generates smart enum instances for all values in the underlying enum.
    /// Creates lookup dictionaries for fast retrieval by enum value or string name.
    /// </summary>
    static SmartEnumBase()
    {
        foreach (var enumValue in Enum.GetValues<TEnum>())
        {
            var name = Enum.GetName(enumValue) ?? enumValue.ToString();
            var instance = (TDerived)Activator.CreateInstance(
                typeof(TDerived),
                System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic,
                binder: null,
                args: new object[] { enumValue, name },
                culture: null
            )!;
            ByEnum[enumValue] = instance;
            ByName[name] = instance;
        }
    }

    /// <summary>
    /// Initializes a new instance of the smart enum with the specified enum value and name.
    /// </summary>
    /// <param name="enumValue">The underlying enum value.</param>
    /// <param name="name">The canonical string name for this enum value.</param>
    protected SmartEnumBase(TEnum enumValue, string name)
    {
        EnumValue = enumValue;
        Name = name;
    }

    /// <summary>
    /// The underlying enum value.
    /// </summary>
    public TEnum EnumValue { get; }

    /// <summary>
    /// The primitive int value of the enum.
    /// </summary>
    public int Value => Convert.ToInt32(EnumValue);

    /// <summary>
    /// The string value of the enum 
    /// </summary>
    public string Name { get; }

    /// <summary>
    /// The lowercase string value of the enum.
    /// </summary>
    public string NameLower => Name.ToLower();

    /// <summary>
    /// The uppercase string value of the enum.
    /// </summary>
    public string NameUpper => Name.ToUpper();

    /// <summary>
    /// The snake_case string value of the enum.
    /// </summary>
    public string NameSnake => Name.ToSnakeCase();

    /// <summary>
    /// The kebab-case string value of the enum.
    /// </summary>
    public string NameKebab => Name.ToKebabCase();

    /// <summary>
    /// The sentence case string value of the enum.
    /// </summary>
    public string NameSentence => Name.ToSentenceCase();

    /// <summary>
    /// The camelCase string value of the enum.
    /// </summary>
    public string NameCamel => Name.ToCamelCase();

    /// <summary>
    /// Returns the canonical string name of this enum value.
    /// </summary>
    public override string ToString() => Name;

    /// <summary>
    /// Returns the canonical string name of this enum value.
    /// </summary>
    public string ToName() => Name;

    /// <summary>
    /// Implicitly converts a smart enum to its underlying enum value.
    /// </summary>
    public static implicit operator TEnum(SmartEnumBase<TEnum, TDerived> smart) => smart.EnumValue;

    /// <summary>
    /// Implicitly converts a smart enum to its primitive int value.
    /// </summary>
    public static implicit operator int(SmartEnumBase<TEnum, TDerived> smart) => smart.Value;

    /// <summary>
    /// Implicitly converts a smart enum to its canonical string name.
    /// </summary>
    public static implicit operator string(SmartEnumBase<TEnum, TDerived> smart) => smart.Name;

    /// <summary>
    /// Gets all instances of this smart enum type.
    /// </summary>
    public static IReadOnlyList<TDerived> List => ByEnum.Values.ToList().AsReadOnly();

    /// <summary>
    /// Returns a comma-separated string of all smart enum names.
    /// </summary>
    /// <returns>A CSV string of all names.</returns>
    public static string Csv => string.Join(", ", ByName.Keys);

    /// <summary>
    /// Gets the smart enum instance for the specified enum value.
    /// </summary>
    /// <param name="enumValue">The enum value to look up.</param>
    /// <returns>The smart enum instance for the specified value.</returns>
    /// <exception cref="ArgumentException">Thrown when no smart enum instance exists for the specified value.</exception>
    public static TDerived FromEnum(TEnum enumValue) =>
        ByEnum.TryGetValue(enumValue, out var smart)
            ? smart
            : throw new ArgumentException($"No {typeof(TDerived).Name} for value {enumValue}");

    /// <summary>
    /// Gets the smart enum instance for the specified string name.
    /// </summary>
    /// <param name="name">The string name to look up (case-insensitive).</param>
    /// <returns>The smart enum instance for the specified name.</returns>
    /// <exception cref="ArgumentException">Thrown when no smart enum instance exists for the specified name.</exception>
    public static TDerived FromName(string name) => FromString(name);
    
    /// <summary>
    /// Gets the smart enum instance for the specified string name.
    /// </summary>
    /// <param name="name">The string name to look up (case-insensitive).</param>
    /// <returns>The smart enum instance for the specified name.</returns>
    /// <exception cref="ArgumentException">Thrown when no smart enum instance exists for the specified name.</exception>
    public static TDerived FromString(string name) =>
        ByName.TryGetValue(name, out var smart)
            ? smart
            : throw new ArgumentException($"No {typeof(TDerived).Name} for name '{name}'");


}

