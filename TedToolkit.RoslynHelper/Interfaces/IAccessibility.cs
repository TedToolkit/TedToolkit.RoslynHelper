// -----------------------------------------------------------------------
// <copyright file="IAccessibility.cs" company="TedToolkit">
// Copyright (c) TedToolkit. All rights reserved.
// Licensed under the MIT license. See LICENSE file in the project root for full license information.
// </copyright>
// -----------------------------------------------------------------------

namespace TedToolkit.RoslynHelper;

/// <summary>
/// The Item that has Accessibility.
/// </summary>
public interface IAccessibility
{
    /// <summary>
    /// Gets or sets the Accessibility.
    /// </summary>
    Accessibility Accessibility { get; set; }
}