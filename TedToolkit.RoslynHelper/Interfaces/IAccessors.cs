// -----------------------------------------------------------------------
// <copyright file="IAccessors.cs" company="TedToolkit">
// Copyright (c) TedToolkit. All rights reserved.
// Licensed under the MIT license. See LICENSE file in the project root for full license information.
// </copyright>
// -----------------------------------------------------------------------

using TedToolkit.RoslynHelper.Syntaxes;

namespace TedToolkit.RoslynHelper;

/// <summary>
/// Get the accessors.
/// </summary>
public interface IAccessors
{
    /// <summary>
    /// Gets accessors.
    /// </summary>
    List<Accessor> Accessors { get; }
}