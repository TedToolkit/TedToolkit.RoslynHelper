// -----------------------------------------------------------------------
// <copyright file="ICref.cs" company="TedToolkit">
// Copyright (c) TedToolkit. All rights reserved.
// Licensed under the MIT license. See LICENSE file in the project root for full license information.
// </copyright>
// -----------------------------------------------------------------------

namespace TedToolkit.RoslynHelper;

/// <summary>
/// For the item that can be a cref.
/// </summary>
public interface ICref
{
    /// <summary>
    /// Get the cref.
    /// </summary>
    /// <param name="builder">builder.</param>
    void ToCref(ref SourceBuilder builder);
}