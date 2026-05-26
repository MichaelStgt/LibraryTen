// <copyright file="ObjectPropertyCopier{TSource,TTarget}.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace System
{
    using System.Reflection;

    /// <summary>
    /// Defines the <see cref="ObjectPropertyCopier{TSource, TTarget}" />.
    /// ImageSource is from: https://www.pluralsight.com/guides/property-copying-between-two-objects-using-reflection.
    /// C:\Learn\C#\020 Docs\Property Copying Between Two Objects using Reflection.docx.
    /// </summary>
    /// <typeparam name="TSource">The source of the object to copy the properties from.</typeparam>
    /// <typeparam name="TTarget">The target, all properties should be copied to.</typeparam>
    public static class ObjectPropertyCopier<TSource, TTarget>
        where TSource : class
        where TTarget : class
    {
        #region Methods

        /// <summary>
        /// The Copy.
        /// </summary>
        /// <param name="source">The source.</param>
        /// <param name="target">The target.</param>
        public static void Copy(TSource source, ref TTarget target)
        {
            var sourceProperties = source.GetType().GetProperties();

            if (target == null)
            {
                var newTarget = GetNewObject<TTarget>() ?? throw new InvalidOperationException("Unable to create a new instance of the target type.");
                target = newTarget;
            }

            var targetProperties = target.GetType().GetProperties();

            foreach (var sourceProperty in sourceProperties)
            {
                PropertyInfo? targetProperty = System.Array.Find(targetProperties, fod => fod.Name.Equals(sourceProperty.Name) && fod.PropertyType.Equals(sourceProperty.PropertyType));

                if (targetProperty != null && targetProperty.CanWrite)
                {
                    targetProperty.SetValue(target, sourceProperty.GetValue(source));
                }
            }
        }

        /// <summary>
        /// The Copy.
        /// </summary>
        /// <param name="source">The source object to copy from.</param>
        /// <param name="target">The target object to copy to.</param>
        public static void Copy(TSource source, TTarget target)
        {
            var sourceProperties = source.GetType().GetProperties();

            if (target == null)
            {
                throw new Exception("Use the ref statement to create a new object");
            }

            var targetProperties = target.GetType().GetProperties();

            foreach (var sourceProperty in sourceProperties)
            {
                var targetProperty = System.Array.Find(targetProperties, fod => fod.Name.Equals(sourceProperty.Name) && fod.PropertyType.Equals(sourceProperty.PropertyType));

                if (targetProperty != null && targetProperty.CanWrite)
                {
                    targetProperty.SetValue(target, sourceProperty.GetValue(source));
                }
            }
        }

        /// <summary>
        /// Empty types.
        /// </summary>
        static readonly Type[] EmptyTypes = Array.Empty<Type>();

        /// <summary>
        /// The GetNewObject.
        /// </summary>
        /// <typeparam name="T">.</typeparam>
        /// <returns>The an object of the type of the Type parameter.</returns>
        public static T? GetNewObject<T>()
        {
            // Use static readonly to avoid repeated allocations (CA1861, CA1825)
            Type[] EmptyTypes = Array.Empty<Type>();
            try
            {
                var ctor = typeof(T).GetConstructor(EmptyTypes);
                if (ctor is null)
                {
                    return default;
                }

                return (T)ctor.Invoke(Array.Empty<object>());
            }
            catch (Exception)
            {
                return default;
            }
        }

        #endregion Methods
    }
}