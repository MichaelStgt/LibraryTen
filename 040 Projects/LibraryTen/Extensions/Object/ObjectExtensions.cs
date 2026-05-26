// <copyright file="ObjectExtensions.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace System
{
    using System.Text.Json.Serialization;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.Linq;
    using System.Linq.Expressions;
    using System.Reflection;
    using System.Text.Json;
    using LibraryTen.Extensions;
    using LibraryTen.Extensions.Attributes;

    /// <summary>
    /// The object extensions.
    /// </summary>
    public static partial class ObjectExtensions
    {
        /// <summary>
        /// Returns all ConstructorInfo(s) that can be assigned from the specified object's type.
        /// https://stackoverflow.com/questions/14122819/use-reflection-in-c-sharp-to-get-a-constructor-that-accepts-a-type-or-a-derived
        /// </summary>
        /// <param name="obj">The target object.</param>
        /// <param name="type">The type to search constructors for.</param>
        /// <returns>An enumerable of ConstructorInfo.</returns>
        #region Methods
        public static IEnumerable<ConstructorInfo> GetConstructorsWithType(this object o, Type type)
        {
            Type baseParameterType = o.GetType();

            IEnumerable<ConstructorInfo> constructors = type.GetConstructors()
                    .Where(ci => ci.GetParameters().Length == 1)
                    .Where(ci => baseParameterType.IsAssignableFrom(ci.GetParameters().First().ParameterType));
            return constructors;

            // return type.GetConstructorsWithType()
            //        .Where(ci => ci.GetParameters().Length == 1)
            //        .Where(ci => baseParameterType.IsAssignableFrom(ci.GetParameters().First().ParameterType));
        }

        /// <summary>
        /// Returns all ConstructorInfo(s) that can be assigned from the specified object's type.
        /// https://stackoverflow.com/questions/14122819/use-reflection-in-c-sharp-to-get-a-constructor-that-accepts-a-type-or-a-derived
        /// </summary>
        /// <param name="obj">The target object.</param>
        /// <param name="type">The type to search constructors for.</param>
        /// <returns>An enumerable of ConstructorInfo.</returns>
        public static List<ConstructorInfo> GetConstructorsXX(Type type, Type baseParameterType)
        {
            List<ConstructorInfo> result = new List<ConstructorInfo>();

            foreach (ConstructorInfo ci in type.GetConstructors())
            {
                var parameters = ci.GetParameters();
                if (parameters.Length != 1)
                {
                    continue;
                }

                ParameterInfo pi = parameters.First();

                if (!baseParameterType.IsAssignableFrom(pi.ParameterType))
                {
                    continue;
                }

                result.Add(ci);
            }

            return result;
        }

        /// <summary>
        /// Returns all ConstructorInfo(s) that can be assigned from the specified object's type.
        /// https://stackoverflow.com/questions/14122819/use-reflection-in-c-sharp-to-get-a-constructor-that-accepts-a-type-or-a-derived
        /// </summary>
        /// <param name="obj">The target object.</param>
        /// <param name="type">The type to search constructors for.</param>
        /// <returns>An enumerable of ConstructorInfo.</returns>
        public static IEnumerable<ConstructorInfo> GetConstructorsWithType(this Type baseParameterType, Type type)
        {
            // The long form of this is above with name GetConstructorsXX()
            // Type baseParameterType = o.GetType();

            IEnumerable<ConstructorInfo> constructors = type.GetConstructors()
                    .Where(ci => ci.GetParameters().Length == 1)
                    .Where(ci => baseParameterType.IsAssignableFrom(ci.GetParameters().First().ParameterType));
            return constructors;
            //return type.GetConstructorsWithType()
            //        .Where(ci => ci.GetParameters().Length == 1)
            //        .Where(ci => baseParameterType.IsAssignableFrom(ci.GetParameters().First().ParameterType));
        }

        /// <summary>
        /// As the string.
        /// </summary>
        /// <param name="obj">The target.</param>
        /// <returns>A string.</returns>
        public static string AsString(this object obj)
        {
            return obj?.ToString() ?? string.Empty;
        }

        /// <summary>
        /// Returns a boolean if the value is in between from and to.
        /// </summary>
        /// <typeparam name="T">.</typeparam>
        /// <param name="value">The value.</param>
        /// <param name="from">The from.</param>
        /// <param name="to">The to.</param>
        /// <param name="includeT">The includeT<see cref="bool"/>.</param>
        /// <returns>A bool.</returns>
        public static bool Between<T>(this T value, T from, T to, bool includeT = true)
            where T : IComparable<T>
        {
            if (includeT)
            {
                return value.CompareTo(from) >= 0 && value.CompareTo(to) <= 0;
            }
            else
            {
                return value.CompareTo(from) > 0 && value.CompareTo(to) < 0;
            }
        }

        /// <summary>
        /// Box the <typeparamref name="T"> </typeparamref>.
        /// </summary>
        /// <typeparam name="T">.</typeparam>
        /// <param name="obj">The target.</param>
        /// <returns>A <typeparamref name="T"/> or null when not convertible.</returns>
        public static T? Box<T>(this object obj)
        {
            // Safe cast: supports reference types and value types via pattern matching.
            return obj is T t ? t : default;
        }

        /// <summary>
        /// Clones the <typeparamref name="T"> </typeparamref>.
        /// </summary>
        /// <typeparam name="T">.</typeparam>
        /// <param name="input">The input.</param>
        /// <returns>A <typeparamref name="T"/> or null if deserialization failed.</returns>
        public static T? Clone<T>(this object input)
        {
            if (input is null)
            {
                return default;
            }

            var json = JsonSerializer.Serialize(input);
            var r = JsonSerializer.Deserialize<T>(json);
            return r;
        }

        /// <summary>
        /// Contains property.
        /// </summary>
        /// <typeparam name="T">.</typeparam>
        /// <param name="obj">The target.</param>
        /// <returns>A bool.</returns>
        public static bool ContainsProperty<T>(this object obj)
        {
            string propertyName = typeof(T).Name;

            if (obj is null)
            {
                return false;
            }

            IEnumerable<string> properties = obj.GetPropertiesNames();
            return properties.Contains(propertyName);
        }

        /// <summary>
        /// Contains property.
        /// </summary>
        /// <param name="obj">The target.</param>
        /// <param name="propertyName">The property name.</param>
        /// <returns>A bool.</returns>
        public static bool ContainsProperty(this object obj, string propertyName)
        {
            if (obj is null || string.IsNullOrEmpty(propertyName))
            {
                return false;
            }

            var properties = obj.GetPropertiesNames();
            return properties.Contains(propertyName);
        }

        /// <summary>
        /// Convert to.
        /// </summary>
        /// <typeparam name="T">.</typeparam>
        /// <param name="obj">The target.</param>
        /// <param name="formatProvider">The formatProvider<see cref="IFormatProvider"/>.</param>
        /// <returns>A <typeparamref name="T"/> or default when conversion fails.</returns>
        public static T? ConvertTo<T>(this object obj, IFormatProvider? formatProvider = null)
        {
            if (obj is T t)
            {
                return t;
            }

            try
            {
                var x = (T)Convert.ChangeType(obj, typeof(T), formatProvider)!;
                return x;
                //// return (T)Convert.ChangeType(target, typeof(T), null);
                //return (T)Convert.ChangeType(obj, typeof(T), formatProvider);
            }
            catch (InvalidCastException)
            {
                return default;
            }
            catch (FormatException)
            {
                return default;
            }
            catch (Exception)
            {
                return default;
            }
        }

        ///// <summary>
        ///// Convert to.
        ///// </summary>
        ///// <param name="obj">The target.</param>
        ///// <param name="type">The target.</param>
        ///// <param name="formatProvider">The formatProvider<see cref="IFormatProvider?"/>.</param>
        ///// <returns>A converted object.</returns>
        ///// <code>
        ///// <![CDATA[
        ///// Temperature cool = new Temperature(5);
        ///// Type[] targetTypes = { typeof(SByte), typeof(Int16), typeof(Int32),
        /////                  typeof(Int64), typeof(Byte), typeof(UInt16),
        /////                  typeof(UInt32), typeof(UInt64), typeof(Decimal),
        /////                  typeof(Single), typeof(Double), typeof(String) };
        ///// CultureInfo provider = new CultureInfo("fr-FR");
        /////
        ///// foreach (Type targetType in targetTypes)
        ///// {
        /////     try
        /////     {
        /////         object value = Convert.ChangeType(cool, targetType, provider);
        /////         Console.WriteLine("Converted {0} {1} to {2} {3}.",
        /////                           cool.GetType().Name, cool.ToString(),
        /////                           targetType.Name, value);
        /////     }
        /////     catch (InvalidCastException)
        /////     {
        /////         Console.WriteLine("Unsupported {0} --> {1} conversion.",
        /////                           cool.GetType().Name, targetType.Name);
        /////     }
        /////     catch (OverflowException)
        /////     {
        /////         Console.WriteLine("{0} is out of range of the {1} type.",
        /////                           cool, targetType.Name);
        /////     }
        ///// }
        ///// ]]>
        ///// </code>
        //public static object? ConvertTo(this object obj, Type type, IFormatProvider? formatProvider = default)
        //{
        //    if (obj.GetType() == type)
        //    {
        //        return obj;
        //    }

        //    try
        //    {
        //        return Convert.ChangeType(obj, type, formatProvider);
        //    }
        //    catch (InvalidCastException)
        //    {
        //        return default;
        //    }
        //    catch (FormatException)
        //    {
        //        return default;
        //    }
        //    catch (Exception)
        //    {
        //        return default;
        //    }
        //}

        /// <summary>
        /// Convert to.
        /// </summary>
        /// <param name="obj">The target.</param>
        /// <param name="type">The target.</param>
        /// <param name="formatProvider">The formatProvider<see cref="IFormatProvider"/>.</param>
        /// <returns>A converted object or null when conversion fails.</returns>
        /// <code>
        /// 
        /// 
        /// 
        /// 
        /// 
        /// 
        /// 
        /// <![CDATA[
        /// Temperature cool = new Temperature(5);
        /// Type[] targetTypes = { typeof(SByte), typeof(Int16), typeof(Int32),
        ///                  typeof(Int64), typeof(Byte), typeof(UInt16),
        ///                  typeof(UInt32), typeof(UInt64), typeof(Decimal),
        ///                  typeof(Single), typeof(Double), typeof(String) };
        /// CultureInfo provider = new CultureInfo("fr-FR");
        /// 
        /// foreach (Type targetType in targetTypes)
        /// {
        ///     try
        ///     {
        ///         object value = Convert.ChangeType(cool, targetType, provider);
        ///         Console.WriteLine("Converted {0} {1} to {2} {3}.",
        ///                           cool.GetType().Name, cool.ToString(),
        ///                           targetType.Name, value);
        ///     }
        ///     catch (InvalidCastException)
        ///     {
        ///         Console.WriteLine("Unsupported {0} --> {1} conversion.",
        ///                           cool.GetType().Name, targetType.Name);
        ///     }
        ///     catch (OverflowException)
        ///     {
        ///         Console.WriteLine("{0} is out of range of the {1} type.",
        ///                           cool, targetType.Name);
        ///     }
        /// }
        /// ]]>
        /// 
        /// 
        /// 
        /// 
        /// 
        /// 
        /// 
        /// </code>
        public static object? ConvertTo(this object obj, Type type, IFormatProvider? formatProvider = default)
        {
            if (obj is null)
            {
                return default;
            }

            if (obj.GetType() == type)
            {
                return obj;
            }

            try
            {
                return Convert.ChangeType(obj, type, formatProvider);
            }
            catch (InvalidCastException)
            {
                return default;
            }
            catch (FormatException)
            {
                return default;
            }
            catch (Exception)
            {
                return default;
            }
        }

        /// <summary>
        /// Copy properties from.
        /// </summary>
        /// <param name="self">The self.</param>
        /// <param name="source">The source.</param>
        public static void CopyPropertiesFrom(this object self, object source)
        {
            ArgumentNullException.ThrowIfNull(source);

            var fromProperties = source.GetType().GetProperties();
            var toProperties = self.GetType().GetProperties();

            foreach (var fromProperty in fromProperties)
            {
                foreach (var toProperty in toProperties)
                {
                    if (fromProperty.Name == toProperty.Name && fromProperty.PropertyType == toProperty.PropertyType && toProperty.CanWrite)
                    {
                        toProperty.SetValue(self, fromProperty.GetValue(source));
                        break;
                    }
                }
            }
        }

        /// <summary>
        /// Copy properties to.
        /// </summary>
        /// <param name="self">The self.</param>
        /// <param name="target">The target.</param>
        public static void CopyPropertiesTo(this object self, object target)
        {
            ArgumentNullException.ThrowIfNull(target);

            var fromProperties = self.GetType().GetProperties();
            var toProperties = target.GetType().GetProperties();

            foreach (var fromProperty in fromProperties)
            {
                foreach (var toProperty in toProperties)
                {
                    if (fromProperty.Name == toProperty.Name && fromProperty.PropertyType == toProperty.PropertyType)
                    {
                        toProperty.SetValue(target, fromProperty.GetValue(self));
                        break;
                    }
                }
            }
        }

        /// <summary>
        /// Deep compare.
        /// </summary>
        /// <param name="obj">The target.</param>
        /// <param name="another">The another.</param>
        /// <returns>A bool.</returns>
        public static bool DeepCompare(this object obj, object another)
        {
            if (ReferenceEquals(obj, another))
            {
                return true;
            }

            if ((obj == null) || (another == null))
            {
                return false;
            }

            if (obj.GetType() != another.GetType())
            {
                return false;
            }

            var objJson = JsonSerializer.Serialize(obj);
            var anotherJson = JsonSerializer.Serialize(another);
            return objJson == anotherJson;

            //var objJson = JsonConvert.SerializeObject(obj);
            //var anotherJson = JsonConvert.SerializeObject(another);

            // return objJson == anotherJson;
        }

        /// <summary>
        /// Returns the Description the Attribute.
        /// </summary>
        /// <typeparam name="T">.</typeparam>
        /// <param name="source">The source.</param>
        /// <returns>A string.</returns>
        public static string DescriptionAttribute<T>(this T source)
        {
            FieldInfo? fi = source?.GetType().GetField(source?.ToString() ?? string.Empty);

            if (fi != null)
            {
                DescriptionAttribute[] attributes = (DescriptionAttribute[])fi.GetCustomAttributes(
                    typeof(DescriptionAttribute), false);

                if (attributes?.Length > 0)
                {
                    return attributes[0].Description;
                }
                else
                {
                    return source?.ToString() ?? string.Empty;
                }
            }
            else
            {
                return string.Empty;
            }
        }

        static JsonSerializerOptions JsonSerializerOptions => new()
        {
            WriteIndented = true,
            RespectNullableAnnotations = true,
        };

        /// <summary>
        /// Dumps the object as a json string Can be used for logging object contents.
        /// </summary>
        /// <typeparam name="T">Type of the object.</typeparam>
        /// <param name="obj">The object to dump. Can be null.</param>
        /// <param name="indent">To indent the result or not.</param>
        /// <returns>the a string representing the object content.</returns>
        public static string Dump<T>(this T obj, bool indent = true)
        {
            JsonSerializerOptions.WriteIndented = indent;

            //JsonSerializerOptions JsonSerializerOptions = new()
            //{
            //    WriteIndented = indent,
            //    RespectNullableAnnotations = true,
            //};

            JsonSerializerOptions jso = JsonSerializerOptions;
            // throw new NotImplementedException("Check this, replaced with System.Text.Json");
            return JsonSerializer.Serialize(obj, jso);
            // Todo: Use this for the Settings
            //return JsonConvert.SerializeObject(obj, indent ? Formatting.Indented : Formatting.None,
            //    new JsonSerializerSettings { NullValueHandling = NullValueHandling.Ignore });
        }

        /// <summary>
        /// Gets the constants.
        /// </summary>
        /// <param name="o">The O.</param>
        /// <returns><![CDATA[List<FieldInfo>]]>.</returns>
        public static List<FieldInfo> GetConstants(this object o)
        {
            ArgumentNullException.ThrowIfNull(o);

            Type type = o.GetType();

            FieldInfo[] fieldInfos = type.GetFields(BindingFlags.Public |
                 BindingFlags.Static | BindingFlags.FlattenHierarchy);

            var result = fieldInfos.Where(fi => fi.IsLiteral && !fi.IsInitOnly).ToList();
            return result;
        }

        /// <summary>
        /// The GetPropertyDescriptors.
        /// </summary>
        /// <typeparam name="T">.</typeparam>
        /// <returns>The <see cref="IEnumerable{PropertyDescriptor}"/>.</returns>
        public static IEnumerable<PropertyDescriptor> GetPropertyDescriptors<T>()
        {
            return TypeDescriptor.GetProperties(typeof(T)).OfType<PropertyDescriptor>();
        }

        /// <summary>
        /// The GetPropertyDescriptors.
        /// </summary>
        /// <typeparam name="T">.</typeparam>
        /// <param name="ignoreAttributes">The ignoreAttributes<see cref="Type[]"/>.</param>
        /// <returns>The <see cref="IEnumerable{PropertyDescriptor}"/>.</returns>
        public static IEnumerable<PropertyDescriptor> GetPropertyDescriptors<T>(Type[]? ignoreAttributes = default)
        {
            if (ignoreAttributes == default)
            {
                return GetPropertyDescriptors<T>().Select(property => property);
            }
            else
            {
                return GetPropertyDescriptors<T>().Where(w => !w.HasAttributes(ignoreAttributes)).Select(property => property);
            }
        }

        /// <summary>
        /// Gets the properties.
        /// </summary>
        /// <param name="obj">The target.</param>
        /// <returns><![CDATA[List<PropertyInfo>]]>.</returns>
        public static List<PropertyInfo> GetProperties(this object obj)
        {
            var properties = obj.GetType().GetProperties();
            return properties.ToList();
        }

        /// <summary>
        /// Gets the properties.
        /// </summary>
        /// <typeparam name="T">.</typeparam>
        /// <param name="obj">The target.</param>
        /// <returns><![CDATA[List<PropertyInfo>]]>.</returns>
        public static List<PropertyInfo> GetProperties<T>(this object obj)
        {
            var properties = new List<PropertyInfo>();
            foreach (var property in obj.GetProperties())
            {
                if (property.PropertyType == typeof(T))
                {
                    properties.Add(property);
                }
            }

            return properties;
        }

        /// <summary>
        /// Gets the properties names.
        /// </summary>
        /// <param name="obj">The target.</param>
        /// <returns><![CDATA[List<string>]]>.</returns>
        public static List<string> GetPropertiesNames(this object obj)
        {
            if (obj is null)
            {
                throw new ArgumentNullException(nameof(obj), "You can not get Properties on a null object");
            }

            var properties = obj.GetProperties();
            return properties.ConvertAll(p => p.Name);
        }

        /// <summary>
        /// Gets the properties values.
        /// </summary>
        /// <typeparam name="T">.</typeparam>
        /// <param name="obj">The target.</param>
        /// <returns><![CDATA[Dictionary<string, T>]]>.</returns>
        public static Dictionary<string, T?> GetPropertiesValues<T>(this object obj)
        {
            var result = new Dictionary<string, T?>();
            var properties = obj.GetProperties();
            foreach (var property in properties)
            {
                var value = obj.GetPropertyValue<T>(property.Name);
                // Behr, Michael: 2025.11.25 - Allow default or null values to be included
                //if (value != null)
                //{
                //    if (!Equals(value, default(T)))
                //    {
                result.Add(property.Name, value);
                //    }
                //}
            }

            return result;

            //var result = new Dictionary<string, T>();
            //var properties = obj.GetProperties();
            //foreach (var property in properties)
            //{
            //    T? value = obj.GetPropertyValue<T>(property.Name);

            //    if (!Equals(value, default(T)))
            //    {
            //        result.Add(property.Name, value);
            //    }
            //}

            //return result;
        }

        /// <summary>
        /// The GetProperty.
        /// </summary>
        /// <typeparam name="T">.</typeparam>
        /// <typeparam name="TProperty">.</typeparam>
        /// <param name="expression">The expression<see cref="Expression{Func{T, TProperty}}"/>.</param>
        /// <returns>The <see cref="PropertyInfo"/>.</returns>
        public static PropertyInfo? GetProperty<T, TProperty>(this Expression<Func<T, TProperty>> expression)
        {
            return expression.Body is MemberExpression memberExpression
                ? memberExpression.Member as PropertyInfo
                : expression.Body is UnaryExpression unaryExpression
                    ? unaryExpression.Operand is MemberExpression unaryMemberExpression
                        ? unaryMemberExpression.Member as PropertyInfo
                        : default
                    : default;
        }

        /// <summary>
        /// Gets the property value.
        /// </summary>
        /// <typeparam name="T">.</typeparam>
        /// <param name="obj">The target.</param>
        /// <returns>A <typeparamref name="T"/> or default.</returns>
        public static T? GetPropertyValue<T>(this object obj)
        {
            if (obj is null)
            {
                return default;
            }

            var targetType = typeof(T);
            var type = obj.GetType();

            // Legacy behaviour: try property whose name equals the type name (keep backward compatibility).
            var legacyProp = type.GetProperty(targetType.Name);
            if (legacyProp != null)
            {
                var legacyValue = legacyProp.GetValue(obj, null);
                if (legacyValue is T legacyT)
                {
                    return legacyT;
                }
                // if value not assignable to T, fallthrough to type-based lookup
            }

            // Helper: matches exact type, nullable underlying type, or assignable (interfaces/base types)
            static bool TypeMatches(Type propertyType, Type desired)
            {
                if (propertyType == desired)
                {
                    return true;
                }

                var underlying = Nullable.GetUnderlyingType(propertyType);
                if (underlying != null && underlying == desired)
                {
                    return true;
                }

                // If desired is interface or base class, allow properties whose type implements/derives it.
                if (desired.IsAssignableFrom(propertyType))
                {
                    return true;
                }

                return false;
            }

            // Find all properties matching the requested property type
            var matches = type.GetProperties(BindingFlags.Instance | BindingFlags.Public)
                              .Where(p => TypeMatches(p.PropertyType, targetType))
                              .ToArray();

            // If exactly one matching property, return its value (unique by type)
            if (matches.Length == 1)
            {
                var value = matches[0].GetValue(obj, null);
                if (value is T t)
                {
                    return t;
                }

                // If property value is null but property type matches desired (nullable/reference),
                // just return default (preserves original behaviour).
                return default;
            }

            // Ambiguous (multiple matches) or no match -> return default to avoid guessing.
            return default;
        }

        /// <summary>
        /// Gets the property value.
        /// </summary>
        /// <typeparam name="T">.</typeparam>
        /// <param name="obj">The target.</param>
        /// <param name="propertyName">The property name.</param>
        /// <returns>A <typeparamref name="T"/> or default.</returns>
        public static T? GetPropertyValue<T>(this object obj, string propertyName)
        {
            if (obj is null || string.IsNullOrEmpty(propertyName))
            {
                return default;
            }

            var type = obj.GetType();

            if (!type.HasPoperty(propertyName))
            {
                return default;
            }

            var property = type.GetProperty(propertyName);
            if (property == null)
            {
                return default;
            }

            var value = property.GetValue(obj, null);

            if (value is T t)
            {
                return t;
            }

            return default;
            // return obj.GetPropertyValue<T>(property);
        }

        /// <summary>
        /// Gets the property value.
        /// </summary>
        /// <param name="obj">The target.</param>
        /// <param name="propertyName">The property name.</param>
        /// <returns>An object or null.</returns>
        public static object? GetPropertyValue(this object obj, string propertyName)
        {
            return obj.GetPropertyValue<object>(propertyName);
        }

        /// <summary>
        /// Gets the value of the property referenced by the expression.
        /// </summary>
        /// <typeparam name="T">The type of the object containing the property.</typeparam>
        /// <typeparam name="TProperty">The type of the property.</typeparam>
        /// <param name="target">The target from which to get the property value.</param>
        /// <param name="expression">The expression.</param>
        /// <returns>The value of the property referenced by the expression.</returns>
        public static TProperty? GetPropertyValue<T, TProperty>(this T target, Expression<Func<T, TProperty>> expression)
        {
            var property = expression.GetProperty();

            return (TProperty?)property?.GetValue(target);
        }

        /// <summary>
        /// The GetTypes.
        /// </summary>
        /// <typeparam name="T">.</typeparam>
        /// <param name="o">The o<see cref="object"/>.</param>
        /// <returns>The <see cref="IEnumerable{Type}"/>.</returns>
        public static IEnumerable<Type> GetTypes<T>(this object? o)
        {
            if (o is null)
            {
                return Enumerable.Empty<Type>();
            }

            var assembly = o.GetType().Assembly;

            IEnumerable<Type> returnValue = assembly.GetTypes().Where(w => w.BaseType == typeof(T));
            return returnValue;
        }

        /// <summary>
        /// The HasPoperty.
        /// </summary>
        /// <param name="type">The type<see cref="Type"/>.</param>
        /// <param name="propertyName">The propertyName<see cref="string"/>.</param>
        /// <returns>The <see cref="bool"/>.</returns>
        public static bool HasPoperty(this Type type, string propertyName)
        {
            if (type is null || string.IsNullOrEmpty(propertyName))
            {
                return false;
            }

            // Type type = instance.GetType();

            if (type.GetProperty(propertyName) == null)
            {
                return false;
            }

            return true;
        }

        /// <summary>
        /// Returns a boolean, if the object is of the given Type parameter.
        /// </summary>
        /// <typeparam name="T">.</typeparam>
        /// <param name="obj">The target.</param>
        /// <returns>A bool.</returns>
        public static bool Is<T>(this object obj)
        {
            return obj is T;
        }

        /// <summary>
        /// Checks if is equal.
        /// </summary>
        /// <param name="obj">The target.</param>
        /// <param name="another">The another.</param>
        /// <returns>A bool.</returns>
        public static bool IsEqual(this object obj, object another)
        {
            if (ReferenceEquals(obj, another))
            {
                return true;
            }

            if ((obj == null) || (another == null))
            {
                return false;
            }

            if (obj.GetType() != another.GetType())
            {
                return false;
            }

            // properties: int, double, DateTime, etc, not class
            if (!obj.GetType().IsClass)
            {
                return obj.Equals(another);
            }

            var result = true;
            foreach (var property in obj.GetType().GetProperties())
            {
                var objValue = property.GetValue(obj);
                var anotherValue = property.GetValue(another);

                // Recursion
                if (objValue != null && anotherValue != null)
                {
                    if (!objValue.DeepCompare(anotherValue))
                    {
                        result = false;
                    }
                }
                else if (objValue != anotherValue) // handles one null, one not null
                {
                    result = false;
                }
            }

            return result;
        }

        /// <summary>
        /// Checks if is not.
        /// </summary>
        /// <typeparam name="T">.</typeparam>
        /// <param name="obj">The target.</param>
        /// <returns>A bool.</returns>
        public static bool IsNot<T>(this object obj)
        {
            return obj is not T;
        }

        /// <summary>
        /// Checks if is not null.
        /// </summary>
        /// <param name="obj">The target.</param>
        /// <returns>A bool.</returns>
        public static bool IsNotNull(this object obj)
        {
            return obj != null;
        }

        /// <summary>
        /// Checks if is null or default.
        /// </summary>
        /// <typeparam name="T">.</typeparam>
        /// <param name="value">The value.</param>
        /// <returns>A bool.</returns>
        public static bool IsNotNullOrDefault<T>(this T value/*, T defaultValue = null*/)
        {
            if (value == null || value.Equals(default(T)))
            {
                return false;
            }

            return true;
        }

        /// <summary>
        /// Checks if is null.
        /// </summary>
        /// <param name="obj">The target.</param>
        /// <returns>A bool.</returns>
        public static bool IsNull(this object obj)
        {
            return obj == null;
        }

        /// <summary>
        /// Checks if is null or default.
        /// </summary>
        /// <typeparam name="T">.</typeparam>
        /// <param name="value">The value.</param>
        /// <returns>A bool.</returns>
        public static bool IsNullOrDefault<T>(this T value/*, T defaultValue = null*/)
        {
            if (value == null || value.Equals(default(T)))
            {
                return true;
            }

            return false;
        }

        /// <summary>
        /// Match properties from.
        /// </summary>
        /// <param name="self">The self.</param>
        /// <param name="source">The source.</param>
        public static void MatchPropertiesFrom(this object self, object source)
        {
            var childProperties = self.GetType().GetProperties();
            foreach (var childProperty in childProperties)
            {
                var attributesForProperty = childProperty.GetCustomAttributes(typeof(MatchPropertyAttribute), true);
                var isOfTypeMatchParentAttribute = false;

                MatchPropertyAttribute? currentAttribute = null;

                foreach (var attribute in attributesForProperty)
                {
                    if (attribute.GetType() == typeof(MatchPropertyAttribute))
                    {
                        isOfTypeMatchParentAttribute = true;
                        currentAttribute = (MatchPropertyAttribute)attribute;
                        break;
                    }
                }

                if (isOfTypeMatchParentAttribute && currentAttribute != null)
                {
                    var parentProperties = source.GetType().GetProperties();
                    object? parentPropertyValue = null;
                    foreach (var parentProperty in parentProperties)
                    {
                        if (parentProperty.Name == currentAttribute.ParentPropertyName)
                        {
                            if (parentProperty.PropertyType == childProperty.PropertyType)
                            {
                                parentPropertyValue = parentProperty.GetValue(source);
                            }
                        }
                    }

                    childProperty.SetValue(self, parentPropertyValue);
                }
            }
        }

        /// <summary>
        /// Sets the property value.
        /// </summary>
        /// <typeparam name="T">.</typeparam>
        /// <param name="obj">The target.</param>
        /// <param name="newValue">The new value.</param>
        /// <returns>A bool.</returns>
        public static bool SetPropertyValue<T>(this object obj, object newValue)
        {
            string propertyName = typeof(T).Name;

            if (obj is null)
            {
                return false;
            }

            PropertyInfo? pi = obj.GetType().GetProperty(propertyName);

            if (pi == null)
            {
                return false;
            }
            else
            {
                pi.SetValue(obj, newValue);
            }

            return true;
        }

        /// <summary>
        /// Sets the value of the property referenced by the expression.
        /// </summary>
        /// <param name="target">The target on which to set the property value.</param>
        /// <param name="propertyName">The name of the property.</param>
        /// <param name="value">The value to set.</param>
        public static void SetPropertyValue(this object target, string propertyName, object? value)
        {
            if (target == null || string.IsNullOrEmpty(propertyName))
            {
                return;
            }

            PropertyInfo property = target.GetType().GetProperty(propertyName)!;
            property.SetValue(target, value);
            return;
        }

        /// <summary>
        /// Sets the value of the property referenced by the expression.
        /// </summary>
        /// <typeparam name="T">The type of the object containing the property.</typeparam>
        /// <typeparam name="TProperty">The type of the property.</typeparam>
        /// <param name="target">The target on which to set the property value.</param>
        /// <param name="expression">The expression.</param>
        /// <param name="value">The value to set.</param>
        public static void SetPropertyValue<T, TProperty>(this T target, Expression<Func<T, TProperty>> expression, TProperty value)
        {
            var property = expression.GetProperty();

            try
            {
                property?.SetValue(target, value, null);
            }
            catch (Exception)
            {
                throw;
            }
        }

        ///// <summary>
        ///// Converts to debug window.
        ///// </summary>
        ///// <param name="obj">The target.</param>
        //public static void ToDebugWindow(this object obj)
        //{
        //    // IDictionary<string, object> output = new Dictionary<string, object();

        //    // Inspiration for this code from https://github.com/jaymedavis/stripe.net
        //    // foreach (PropertyInfo property in target.GetType().GetAllDeclaredProperties())
        //    foreach (PropertyInfo property in obj.GetType().GetAllDeclaredProperties())
        //    {
        //        // if (property.CanWrite)
        //        if (property.CanRead)
        //        {
        //            object value = property.GetValue(obj, null);

        //            string propName = property.Name;
        //            if (value == null)
        //            {
        //                continue;
        //            }

        //            // JsonPropertyNameAttribute popOver = new JsonPropertyNameAttribute(propName);
        //            // Replace the JsonPropertyAttribute with JsonPropertyNameAttribute if exists
        //            if (property.CustomAttributes.Any(popOver => popOver.AttributeType == typeof(JsonPropertyNameAttribute)))
        //            {
        //                // Get the JsonPropertyAttribute for this property, which will give us its JSON name
        //                JsonPropertyNameAttribute attribute = property.GetCustomAttributes(typeof(JsonPropertyNameAttribute), false).Cast<JsonPropertyNameAttribute>().FirstOrDefault();

        //                propName = attribute != null ? attribute.Name : property.Name;
        //            }

        //            if (value.GetType().GetTypeInfo().IsEnum)
        //            {
        //                value = ((Enum)value).ToSerializedString();
        //            }

        //            /*
        //            <Span FontAttributes="Bold" Text="LongDatePattern: " TextColor="{checkBox:StaticResource Gray100}" />
        //            <Span checkBox:Name="LongDatePatternSpan" Text="{checkBox:Binding DateTimeFormatInfo.LongDatePattern, Mode=OneWay}" />
        //            <Span Text="{checkBox:Static checkBox:Environment.NewLine}" />
        //            <!-- -->

        //             */
        //            string result = $"<!-- {propName} -->";
        //            // Debug.WriteLine(result);
        //            result = $"<Span FontAttributes=\"Bold\" Text=\"{propName}: \" TextColor=\"{{checkBox:StaticResource Gray100}}\" />";
        //            // Debug.WriteLine(result);
        //            result = $"<Span checkBox:Name=\"{propName}Span\" Text=\"{{checkBox:Binding DateTimeFormatInfo.{propName}, Mode=OneWay}}\" />";
        //            // Debug.WriteLine(result);
        //            result = $"<Span Text=\"{{checkBox:Static checkBox:Environment.NewLine}}\" />";
        //            // Debug.WriteLine(result);
        //        }
        //    }
        //}

        /// <summary>
        /// Converts to debug window.
        /// </summary>
        /// <param name="obj">The target.</param>
        public static void ToDebugWindow(this object obj)
        {
            if (obj is null)
            {
                Debug.WriteLine($"{nameof(ObjectExtensions)}.{nameof(ToDebugWindow)}(this object obj), obj is null");

                return;
            }

            // Inspiration for this code from https://github.com/jaymedavis/stripe.net
            foreach (PropertyInfo property in obj.GetType().GetAllDeclaredProperties())
            {
                if (property.CanRead)
                {
                    object? value = property.GetValue(obj, null);

                    string propName = property.Name;
                    if (value == null)
                    {
                        continue;
                    }

                    if (property.CustomAttributes.Any(x => x.AttributeType == typeof(JsonPropertyNameAttribute)))
                    {
                        // Get the JsonPropertyAttribute for this property, which will give us its JSON name
                        JsonPropertyNameAttribute? attribute = property.GetCustomAttributes(typeof(JsonPropertyNameAttribute), false).Cast<JsonPropertyNameAttribute>().FirstOrDefault();

                        propName = attribute != null ? attribute.Name : property.Name;
                    }

                    if (value.GetType().GetTypeInfo().IsEnum)
                    {
                        value = ((Enum)value).ToSerializedString();
                    }

                    string result = $"<!-- {propName} -->";
                    result = $"<Span FontAttributes=\"Bold\" Text=\"{propName}: \" TextColor=\"{{checkBox:StaticResource Gray100}}\" />";
                    result = $"<Span checkBox:Name=\"{propName}Span\" Text=\"{{checkBox:Binding DateTimeFormatInfo.{propName}, Mode=OneWay}}\" />";
                    result = $"<Span Text=\"{{checkBox:Static checkBox:Environment.NewLine}}\" />";
                }
            }
        }

        ///// <summary>
        ///// Converts to dictionary.
        ///// </summary>
        ///// <param name="obj">The target.</param>
        ///// <returns><![CDATA[IDictionary<string, object>]]>.</returns>
        //public static IDictionary<string, object> ToDictionary(this object obj)
        //{
        //    IDictionary<string, object> output = new Dictionary<string, object>();

        //    // Inspiration for this code from https://github.com/jaymedavis/stripe.net
        //    foreach (PropertyInfo property in obj.GetType().GetAllDeclaredProperties())
        //    {
        //        object value = property.GetValue(obj, null);

        //        string propName = property.Name;

        //        if (value == null)
        //        {
        //            continue;
        //        }

        //        if (property.CustomAttributes.Any(popOver => popOver.AttributeType == typeof(JsonPropertyNameAttribute)))
        //        {

        //            // Get the JsonPropertyAttribute for this property, which will give us its JSON name
        //            JsonPropertyNameAttribute attribute = property.GetCustomAttributes(typeof(JsonPropertyNameAttribute), false).Cast<JsonPropertyNameAttribute>().FirstOrDefault();
        //            propName = attribute != null ? attribute.Name : property.Name;
        //        }

        //        //if (property.CustomAttributes.Any(popOver => popOver.AttributeType == typeof(JsonPropertyAttribute)))
        //        //{

        //        //    // Get the JsonPropertyAttribute for this property, which will give us its JSON name
        //        //    JsonPropertyAttribute attribute = property.GetCustomAttributes(typeof(JsonPropertyAttribute), false).Cast<JsonPropertyAttribute>().FirstOrDefault();
        //        //    propName = attribute != null ? attribute.PropertyName : property.Name;
        //        //}

        //        if (value.GetType().GetTypeInfo().IsEnum)
        //        {
        //            value = ((Enum)value).ToSerializedString();
        //        }

        //        // Debug.WriteLine($"ContentPosition: {propName}, PropertyType: {property.PropertyType.ToString()}");
        //        output.Add(propName, value);
        //    }

        //    return output;
        //}

        /// <summary>
        /// Converts to dictionary.
        /// </summary>
        /// <param name="obj">The target.</param>
        /// <returns><![CDATA[IDictionary<string, object>]]>.</returns>
        public static IDictionary<string, object> ToDictionary(this object obj)
        {
            var output = new Dictionary<string, object>();

            if (obj is null)
            {
                return output;
            }

            // Inspiration for this code from https://github.com/jaymedavis/stripe.net
            foreach (PropertyInfo property in obj.GetType().GetAllDeclaredProperties())
            {
                object? value = property.GetValue(obj, null);

                string propName = property.Name;

                if (value == null)
                {
                    continue;
                }

                if (property.CustomAttributes.Any(x => x.AttributeType == typeof(JsonPropertyNameAttribute)))
                {

                    // Get the JsonPropertyAttribute for this property, which will give us its JSON name
                    JsonPropertyNameAttribute? attribute = property.GetCustomAttributes(typeof(JsonPropertyNameAttribute), false).Cast<JsonPropertyNameAttribute>().FirstOrDefault();
                    propName = attribute != null ? attribute.Name : property.Name;
                }

                //if (property.CustomAttributes.Any(popOver => popOver.AttributeType == typeof(JsonPropertyAttribute)))
                //{

                //    // Get the JsonPropertyAttribute for this property, which will give us its JSON name
                //    JsonPropertyAttribute attribute = property.GetCustomAttributes(typeof(JsonPropertyAttribute), false).Cast<JsonPropertyAttribute>().FirstOrDefault();
                //    propName = attribute != null ? attribute.PropertyName : property.Name;
                //}

                if (value.GetType().GetTypeInfo().IsEnum)
                {
                    value = ((Enum)value).ToSerializedString();
                }

                // Debug.WriteLine($"ContentPosition: {propName}, PropertyType: {property.PropertyType.ToString()}");
                output.Add(propName, value);
            }

            return output;
        }

        /// <summary>
        /// The TryGetPoperty.
        /// </summary>
        /// <param name="type">The type<see cref="Type"/>.</param>
        /// <param name="propertyName">The propertyName<see cref="string"/>.</param>
        /// <param name="returnValue">The returnValue<see cref="object"/>.</param>
        /// <returns>The <see cref="bool"/>.</returns>
        public static bool TryGetPoperty(this Type type, string propertyName, out object? returnValue)
        {
            // Type type = instance.GetType();

            if (type.GetProperty(propertyName) == null)
            {
                returnValue = null;
                return false;
            }
            else
            {
                returnValue = type.GetProperty(propertyName);
                return true;
            }
        }

        /// <summary>
        /// Try set property.
        /// </summary>
        /// <param name="obj">The target.</param>
        /// <param name="propertyName">The property name.</param>
        /// <param name="property">The property.</param>
        /// <param name="result">The result.</param>
        /// <returns>A bool.</returns>
        public static bool TrySetProperty(this object obj, string propertyName, object property, out object? result)
        {
            if (string.IsNullOrEmpty(propertyName))
            {
                throw new ArgumentException($"ContentPosition can not be null or EmptyList to set '{obj.GetType().FullName}' to a value of type '{property.GetType()}'.");
            }

            if (property == null)
            {
                result = default;
                return false;
            }

            try
            {
                var properties = obj.GetPropertiesNames();

                if (properties.Contains(propertyName))
                {
                    var targetProperties = obj.GetType().GetProperties();

                    PropertyInfo? targetProperty = System.Array.Find(targetProperties, fod => fod.Name.Equals(propertyName));

                    if (targetProperty != null)
                    {
                        if (targetProperty.PropertyType.Equals(property.GetType()))
                        {
                            if (targetProperty.CanWrite)
                            {
                                targetProperty.SetValue(obj, property);
                                result = targetProperty;
                                return true;
                            }
                        }
                        else
                        {
                            throw new ArgumentException($"Object of type '{targetProperty.PropertyType}' can not be set to type '{property.GetType()}' on object '{obj.GetType().FullName}'.");
                        }
                    }
                }
            }
            catch (System.ArgumentException)
            {
                throw;
                // Object of type 'System.Int32' cannot be converted to type 'System.String'.'
                // throw new ArgumentException($"Object of type '{targetProperty.PropertyType}' can not be set to type '{property.GetType()}' on object '{target.GetType().FullName}'.");
            }
            catch (Exception)
            {
                throw;
            }

            result = null;
            return false;
        }

        /// <summary>
        /// Try set property.
        /// </summary>
        /// <param name="obj">The target.</param>
        /// <param name="propertyName">The property name.</param>
        /// <param name="property">The property.</param>
        /// <param name="targetType">The property.</param>
        /// <returns>A bool.</returns>
        public static bool TrySetProperty(this object obj, string propertyName, object property, Type targetType)
        {
            if (string.IsNullOrEmpty(propertyName))
            {
                throw new ArgumentException($"ContentPosition can not be null or EmptyList to set '{obj.GetType().FullName}' to a value of type '{property.GetType()}'.");
            }

            if (property == null)
            {
                return false;
            }

            PropertyInfo? targetProperty = null;

            try
            {
                var properties = obj.GetPropertiesNames();

                if (properties.Contains(propertyName))
                {
                    var targetProperties = obj.GetType().GetProperties();

                    targetProperty = System.Array.Find(targetProperties, fod => fod.Name.Equals(propertyName));

                    if (targetProperty != null && targetProperty.CanWrite)
                    {
                        if (targetType == typeof(DateTime))
                        {
                            bool canConvert = DateTime.TryParse(property.ToString(), out DateTime dateTime);

                            if (canConvert)
                            {
                                targetProperty.SetValue(obj, dateTime);
                                // _ = bl.TrySetProperty<DateTime>(checkBox.Name, dateTime);
                            }
                        }
                        else
                        {
                            targetProperty.SetValue(obj, property.ConvertTo(targetType));
                        }

                        return true;
                    }
                }
            }
            catch (System.ArgumentException)
            {
                throw;
            }
            catch (Exception)
            {
                throw;
            }

            // result = null;
            return false;
        }

        /// <summary>
        /// Try set property.
        /// </summary>
        /// <typeparam name="T">.</typeparam>
        /// <param name="obj">The target.</param>
        /// <param name="propertyName">The property name.</param>
        /// <param name="property">The property.</param>
        /// <returns>A bool.</returns>
        public static bool TrySetProperty<T>(this object? obj, string propertyName, object property)
        {
            // throw new Exception("Check the Changes to the type of obj to nullable");

            if (obj is null)
            {
                throw new ArgumentException($"Object can not be null");
            }

            if (string.IsNullOrEmpty(propertyName))
            {
                throw new ArgumentException($"ContentPosition can not be null or EmptyList to set '{obj.GetType().FullName}' to a value of type '{property.GetType()}'.");
            }

            if (property == null)
            {
                return false;
            }

            PropertyInfo? targetProperty = null;

            try
            {
                var properties = obj.GetPropertiesNames();

                if (properties.Contains(propertyName))
                {
                    var targetProperties = obj.GetType().GetProperties();

                    targetProperty = System.Array.Find(targetProperties, fod => fod.Name.Equals(propertyName));

                    if (targetProperty != null && targetProperty.CanWrite)
                    {
                        if (typeof(T) == typeof(DateTime))
                        {
                            bool canConvert = DateTime.TryParse(property.ToString(), out DateTime dateTime);

                            if (canConvert)
                            {
                                targetProperty.SetValue(obj, dateTime);
                                // _ = bl.TrySetProperty<DateTime>(checkBox.Name, dateTime);
                            }
                        }
                        else if (typeof(T) == typeof(DateTimeOffset))
                        {
                            bool canConvert = DateTimeOffset.TryParse(property.ToString(), out DateTimeOffset dateTimeOffset);

                            if (canConvert)
                            {
                                targetProperty.SetValue(obj, dateTimeOffset);
                                // _ = bl.TrySetProperty<DateTime>(checkBox.Name, dateTime);
                            }
                        }
                        else if (typeof(T) == typeof(bool))
                        {
                            bool canConvert = bool.TryParse(property.ToString(), out bool boolValue);

                            if (canConvert)
                            {
                                targetProperty.SetValue(obj, boolValue);
                                // _ = bl.TrySetProperty<DateTime>(checkBox.Name, dateTime);
                            }
                        }
                        else if (typeof(T) == typeof(byte[]))
                        {
                            targetProperty.SetValue(obj, property);
                        }
                        else if (typeof(T) == typeof(Command))
                        {
                            // Debug.WriteLine(string.Empty);
                        }
                        else if (typeof(T) == typeof(Enum))
                        {
                            targetProperty.SetValue(obj, property.ConvertTo<T>());
                        }
                        else
                        {
                            targetProperty.SetValue(obj, property.ConvertTo<T>());
                        }

                        return true;
                    }
                }
            }
            catch (System.ArgumentException)
            {
                throw;
            }
            catch (Exception)
            {
                throw;
            }

            // result = null;
            return false;
        }

        /// <summary>
        /// Try set property value.
        /// </summary>
        /// <param name="target">The target.</param>
        /// <param name="propertyName">The property name.</param>
        /// <param name="newValue">The new value.</param>
        /// <returns>A bool.</returns>
        public static bool TrySetPropertyValue(this object target, string propertyName, object newValue)
        {
            if (target is null || string.IsNullOrEmpty(propertyName))
            {
                return false;
            }

            try
            {
                PropertyInfo? pi = target.GetType().GetProperty(propertyName);

                if (pi != null)
                {
                    pi.SetValue(target, newValue);
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch (Exception)
            {
                return false;
            }
        }

        ///// <summary>
        ///// The TryGetPoperty.
        ///// </summary>
        ///// <param name="type">The type<see cref="Type"/>.</param>
        ///// <param name="propertyName">The propertyName<see cref="string"/>.</param>
        ///// <param name="returnValue">The returnValue<see cref="object"/>.</param>
        ///// <returns>The <see cref="bool"/>.</returns>
        //public static bool TryGetPoperty(this Type type, string propertyName, out object? returnValue)
        //{
        //    if (type.GetProperty(propertyName) == null)
        //    {
        //        returnValue = null;
        //        return false;
        //    }
        //    else
        //    {
        //        returnValue = type.GetProperty(propertyName);
        //        return true;
        //    }
        //}

        ///// <summary>
        ///// Try set property.
        ///// </summary>
        ///// <param name="obj">The target.</param>
        ///// <param name="propertyName">The property name.</param>
        ///// <param name="property">The property.</param>
        ///// <param name="result">The result.</param>
        ///// <returns>A bool.</returns>
        //public static bool TrySetProperty(this object obj, string propertyName, object property, out object? result)
        //{
        //    if (string.IsNullOrEmpty(propertyName))
        //    {
        //        throw new ArgumentException($"ContentPosition can not be null or EmptyList to set '{obj.GetType().FullName}' to a value of type '{property.GetType()}'.");
        //    }

        //    if (property == null)
        //    {
        //        result = default;
        //        return false;
        //    }

        //    // PropertyInfo targetProperty = null;
        //    try
        //    {
        //        var properties = obj.GetPropertiesNames();

        //        if (properties.Contains(propertyName))
        //        {
        //            var targetProperties = obj.GetType().GetProperties();

        //            PropertyInfo? targetProperty = System.Array.Find(targetProperties, fod => fod.Name.Equals(propertyName));

        //            if (targetProperty.PropertyType.Equals(property.GetType()))
        //            {
        //                if (targetProperty != null && targetProperty?.CanWrite == true)
        //                {
        //                    targetProperty.SetValue(obj, property);
        //                    result = targetProperty;
        //                    return true;
        //                }
        //            }
        //            else
        //            {
        //                throw new ArgumentException($"Object of type '{targetProperty.PropertyType}' can not be set to type '{property.GetType()}' on object '{obj.GetType().FullName}'.");
        //            }
        //        }
        //    }
        //    catch (System.ArgumentException)
        //    {
        //        throw;
        //        // Object of type 'System.Int32' cannot be converted to type 'System.String'.'
        //        // throw new ArgumentException($"Object of type '{targetProperty.PropertyType}' can not be set to type '{property.GetType()}' on object '{target.GetType().FullName}'.");
        //    }

        //    // catch (System.NullReferenceException)
        //    // {
        //    //    throw new NullReferenceException($"The Property {propertyName} does not exist in the target object!");
        //    // }
        //    catch (Exception)
        //    {
        //        throw;
        //    }

        //    result = null;
        //    return false;
        //}

        ///// <summary>
        ///// Try set property.
        ///// </summary>
        ///// <param name="obj">The target.</param>
        ///// <param name="propertyName">The property name.</param>
        ///// <param name="property">The property.</param>
        ///// <param name="targetType">The property.</param>
        ///// <returns>A bool.</returns>
        //public static bool TrySetProperty(this object obj, string propertyName, object property, Type targetType)
        //{
        //    if (string.IsNullOrEmpty(propertyName))
        //    {
        //        throw new ArgumentException($"ContentPosition can not be null or EmptyList to set '{obj.GetType().FullName}' to a value of type '{property.GetType()}'.");
        //    }

        //    if (property == null)
        //    {
        //        return false;
        //    }

        //    PropertyInfo targetProperty = null;

        //    try
        //    {
        //        var properties = obj.GetPropertiesNames();

        //        if (properties.Contains(propertyName))
        //        {
        //            var targetProperties = obj.GetType().GetProperties();

        //            targetProperty = System.Array.Find(targetProperties, fod => fod.Name.Equals(propertyName));

        //            if (targetProperty != null && targetProperty?.CanWrite == true)
        //            {
        //                if (targetType == typeof(DateTime))
        //                {
        //                    bool canConvert = DateTime.TryParse(property.ToString(), out DateTime dateTime);

        //                    if (canConvert)
        //                    {
        //                        targetProperty.SetValue(obj, dateTime);
        //                        // _ = bl.TrySetProperty<DateTime>(checkBox.Name, dateTime);
        //                    }
        //                }
        //                else
        //                {
        //                    targetProperty.SetValue(obj, property.ConvertTo(targetType));
        //                }

        //                return true;
        //            }
        //        }
        //    }
        //    catch (System.ArgumentException)
        //    {
        //        throw;
        //    }
        //    catch (Exception)
        //    {
        //        throw;
        //    }

        //    // result = null;
        //    return false;
        //}

        ///// <summary>
        ///// Try set property.
        ///// </summary>
        ///// <typeparam name="T">.</typeparam>
        ///// <param name="obj">The target.</param>
        ///// <param name="propertyName">The property name.</param>
        ///// <param name="property">The property.</param>
        ///// <returns>A bool.</returns>
        //public static bool TrySetProperty<T>(this object? obj, string propertyName, object property)
        //{
        //    // throw new Exception("Check the Changes to the type of obj to nullable");

        //    if (obj is null)
        //    {
        //        throw new ArgumentException($"Object can not be null");
        //    }

        //    if (string.IsNullOrEmpty(propertyName))
        //    {
        //        throw new ArgumentException($"ContentPosition can not be null or EmptyList to set '{obj.GetType().FullName}' to a value of type '{property.GetType()}'.");
        //    }

        //    if (property == null)
        //    {
        //        return false;
        //    }

        //    PropertyInfo targetProperty = null;

        //    try
        //    {
        //        var properties = obj.GetPropertiesNames();

        //        if (properties.Contains(propertyName))
        //        {
        //            var targetProperties = obj.GetType().GetProperties();

        //            targetProperty = System.Array.Find(targetProperties, fod => fod.Name.Equals(propertyName));

        //            if (targetProperty != null && targetProperty?.CanWrite == true)
        //            {
        //                if (typeof(T) == typeof(DateTime))
        //                {
        //                    bool canConvert = DateTime.TryParse(property.ToString(), out DateTime dateTime);

        //                    if (canConvert)
        //                    {
        //                        targetProperty.SetValue(obj, dateTime);
        //                        // _ = bl.TrySetProperty<DateTime>(checkBox.Name, dateTime);
        //                    }
        //                }
        //                else if (typeof(T) == typeof(DateTimeOffset))
        //                {
        //                    bool canConvert = DateTimeOffset.TryParse(property.ToString(), out DateTimeOffset dateTimeOffset);

        //                    if (canConvert)
        //                    {
        //                        targetProperty.SetValue(obj, dateTimeOffset);
        //                        // _ = bl.TrySetProperty<DateTime>(checkBox.Name, dateTime);
        //                    }
        //                }
        //                else if (typeof(T) == typeof(DateTimeOffset))
        //                {
        //                    bool canConvert = bool.TryParse(property.ToString(), out bool boolValue);

        //                    if (canConvert)
        //                    {
        //                        targetProperty.SetValue(obj, boolValue);
        //                        // _ = bl.TrySetProperty<DateTime>(checkBox.Name, dateTime);
        //                    }
        //                }
        //                else if (typeof(T) == typeof(byte[]))
        //                {
        //                    targetProperty.SetValue(obj, property);
        //                }
        //                else if (typeof(T) == typeof(Command))
        //                {
        //                    // Debug.WriteLine(string.Empty);
        //                }
        //                else if (typeof(T) == typeof(Enum))
        //                {
        //                    targetProperty.SetValue(obj, property.ConvertTo<T>());
        //                }
        //                else
        //                {
        //                    targetProperty.SetValue(obj, property.ConvertTo<T>());
        //                }

        //                return true;
        //            }
        //        }
        //    }
        //    catch (System.ArgumentException)
        //    {
        //        throw;
        //    }
        //    catch (Exception)
        //    {
        //        throw;
        //    }

        //    // result = null;
        //    return false;
        //}

        ///// <summary>
        ///// Try set property value.
        ///// </summary>
        ///// <param name="target">The target.</param>
        ///// <param name="propertyName">The property name.</param>
        ///// <param name="newValue">The new value.</param>
        ///// <returns>A bool.</returns>
        //public static bool TrySetPropertyValue(this object target, string propertyName, object newValue)
        //{
        //    if (target is null || string.IsNullOrEmpty(propertyName))
        //    {
        //        return false;
        //    }

        //    try
        //    {
        //        PropertyInfo pi = target.GetType().GetProperty(propertyName);

        //        if (pi != null)
        //        {
        //            pi.SetValue(target, newValue);
        //            return true;
        //        }
        //        else
        //        {
        //            return false;
        //        }
        //    }
        //    catch (Exception)
        //    {
        //        return false;
        //    }
        //}

        #endregion
    }
}