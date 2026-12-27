// -----------------------------------------------------------------------
// <copyright file="IArguments.cs" company="TedToolkit">
// Copyright (c) TedToolkit. All rights reserved.
// Licensed under the MIT license. See LICENSE file in the project root for full license information.
// </copyright>
// -----------------------------------------------------------------------

using TedToolkit.RoslynHelper.Syntaxes;

namespace TedToolkit.RoslynHelper;

/// <summary>
/// The arguments.
/// </summary>
public interface IArguments
{
    /// <summary>
    /// Gets arguments.
    /// </summary>
    List<Argument> Arguments { get; }
}