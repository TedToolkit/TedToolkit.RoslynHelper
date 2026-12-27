// -----------------------------------------------------------------------
// <copyright file="DescriptionSee.cs" company="TedToolkit">
// Copyright (c) TedToolkit. All rights reserved.
// Licensed under the MIT license. See LICENSE file in the project root for full license information.
// </copyright>
// -----------------------------------------------------------------------

namespace TedToolkit.RoslynHelper.Syntaxes;

/// <summary>
/// See.
/// </summary>
/// <param name="cref">cref.</param>
public sealed class DescriptionSee(ICref cref) : IDescriptionItem
{
    /// <inheritdoc />
    public void ToDescription(ref SourceBuilder builder)
    {
        builder.Append("/// <see cref=\"");
        cref.ToCref(ref builder);
        builder.AppendLine("\"/>");
    }
}