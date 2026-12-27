// -----------------------------------------------------------------------
// <copyright file="IRootDescription.cs" company="TedToolkit">
// Copyright (c) TedToolkit. All rights reserved.
// Licensed under the MIT license. See LICENSE file in the project root for full license information.
// </copyright>
// -----------------------------------------------------------------------

namespace TedToolkit.RoslynHelper;

/// <summary>
/// The item that has description.
/// </summary>
public interface IRootDescription
{
    /// <summary>
    /// Gets the Description.
    /// </summary>
    List<IRootDescriptionItem> RootDescriptions { get; }
}