// -----------------------------------------------------------------------
// <copyright file="ParameterKind.cs" company="TedToolkit">
// Copyright (c) TedToolkit. All rights reserved.
// Licensed under the MIT license. See LICENSE file in the project root for full license information.
// </copyright>
// -----------------------------------------------------------------------

namespace TedToolkit.RoslynHelper;

/// <summary>
/// The kind of the parameter.
/// </summary>
public enum ParameterKind
{
    /// <summary>
    /// No declarations.
    /// </summary>
    NONE = 0,

    /// <summary>
    /// <see langword="this"/>.
    /// </summary>
    THIS = 1,

    /// <summary>
    /// <see langword="params"/>.
    /// </summary>
    PARAMS = 2,
}