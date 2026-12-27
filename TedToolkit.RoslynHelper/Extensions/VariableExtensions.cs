// -----------------------------------------------------------------------
// <copyright file="VariableExtensions.cs" company="TedToolkit">
// Copyright (c) TedToolkit. All rights reserved.
// Licensed under the MIT license. See LICENSE file in the project root for full license information.
// </copyright>
// -----------------------------------------------------------------------

using System.Runtime.CompilerServices;

using TedToolkit.RoslynHelper.Syntaxes;

namespace TedToolkit.RoslynHelper;

/// <summary>
/// The extensions for the <see cref="IVariable"/>.
/// </summary>
public static class VariableExtensions
{
#pragma warning disable CA1034
    extension<TItem>(TItem instance)
        where TItem : class, IVariable
#pragma warning restore CA1034
    {
        /// <summary>
        /// Gets the name.
        /// </summary>
        public SimpleNameExpression Name
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get
            {
                return new(instance.Variable);
            }
        }
    }
}