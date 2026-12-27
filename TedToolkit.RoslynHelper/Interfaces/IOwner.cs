// -----------------------------------------------------------------------
// <copyright file="IOwner.cs" company="TedToolkit">
// Copyright (c) TedToolkit. All rights reserved.
// Licensed under the MIT license. See LICENSE file in the project root for full license information.
// </copyright>
// -----------------------------------------------------------------------

namespace TedToolkit.RoslynHelper;

/// <summary>
/// Something that has an owner.
/// </summary>
public interface IOwner
{
    /// <summary>
    /// Gets or sets the owner.
    /// </summary>
    string Owner { get; set; }
}