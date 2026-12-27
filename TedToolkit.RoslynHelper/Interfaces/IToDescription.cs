// -----------------------------------------------------------------------
// <copyright file="IToDescription.cs" company="TedToolkit">
// Copyright (c) TedToolkit. All rights reserved.
// Licensed under the MIT license. See LICENSE file in the project root for full license information.
// </copyright>
// -----------------------------------------------------------------------

namespace TedToolkit.RoslynHelper;

/// <summary>
/// ToGet the description.
/// </summary>
public interface IToDescription
{
    /// <summary>
    /// Get the description.
    /// </summary>
    /// <param name="builder">builder.</param>
    void ToDescription(ref SourceBuilder builder);
}