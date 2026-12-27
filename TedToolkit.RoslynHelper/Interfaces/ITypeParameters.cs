// -----------------------------------------------------------------------
// <copyright file="ITypeParameters.cs" company="TedToolkit">
// Copyright (c) TedToolkit. All rights reserved.
// Licensed under the MIT license. See LICENSE file in the project root for full license information.
// </copyright>
// -----------------------------------------------------------------------

using TedToolkit.RoslynHelper.Syntaxes;

namespace TedToolkit.RoslynHelper;

/// <summary>
/// For the items that has type parameters.
/// </summary>
public interface ITypeParameters
{
    /// <summary>
    /// Gets the type parameters.
    /// </summary>
    List<TypeParameter> TypeParameters { get; }
}