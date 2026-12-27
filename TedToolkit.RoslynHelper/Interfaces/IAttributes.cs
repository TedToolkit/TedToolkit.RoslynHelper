// -----------------------------------------------------------------------
// <copyright file="IAttributes.cs" company="TedToolkit">
// Copyright (c) TedToolkit. All rights reserved.
// Licensed under the MIT license. See LICENSE file in the project root for full license information.
// </copyright>
// -----------------------------------------------------------------------

namespace TedToolkit.RoslynHelper;

/// <summary>
/// HasAttributes.
/// </summary>
public interface IAttributes
{
    /// <summary>
    /// Gets attributes.
    /// </summary>
    List<Syntaxes.ConditionalItem<Syntaxes.Attribute>> Attributes { get; }
}