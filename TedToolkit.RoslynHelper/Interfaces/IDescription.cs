// -----------------------------------------------------------------------
// <copyright file="IDescription.cs" company="TedToolkit">
// Copyright (c) TedToolkit. All rights reserved.
// Licensed under the MIT license. See LICENSE file in the project root for full license information.
// </copyright>
// -----------------------------------------------------------------------

namespace TedToolkit.RoslynHelper;

/// <summary>
/// The item that has description.
/// </summary>
public interface IDescription
{
    /// <summary>
    /// Gets the Description.
    /// </summary>
    List<IDescriptionItem> Descriptions { get; }

    /// <summary>
    /// Change to the root.
    /// </summary>
    /// <returns>root item.</returns>
    IRootDescriptionItem ToRoot();
}