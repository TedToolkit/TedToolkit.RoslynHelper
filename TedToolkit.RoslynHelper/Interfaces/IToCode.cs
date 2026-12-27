// -----------------------------------------------------------------------
// <copyright file="IToCode.cs" company="TedToolkit">
// Copyright (c) TedToolkit. All rights reserved.
// Licensed under the MIT license. See LICENSE file in the project root for full license information.
// </copyright>
// -----------------------------------------------------------------------

namespace TedToolkit.RoslynHelper;

/// <summary>
/// For the codes.
/// </summary>
public interface IToCode
{
    /// <summary>
    /// Get the codes.
    /// </summary>
    /// <param name="builder">builder.</param>
    void ToCode(ref SourceBuilder builder);
}