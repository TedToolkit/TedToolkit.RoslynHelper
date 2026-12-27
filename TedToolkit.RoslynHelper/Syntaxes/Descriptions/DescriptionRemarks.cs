// -----------------------------------------------------------------------
// <copyright file="DescriptionRemarks.cs" company="TedToolkit">
// Copyright (c) TedToolkit. All rights reserved.
// Licensed under the MIT license. See LICENSE file in the project root for full license information.
// </copyright>
// -----------------------------------------------------------------------

namespace TedToolkit.RoslynHelper.Syntaxes;

/// <summary>
/// Remarks.
/// </summary>
/// <param name="descriptions">Descriptions.</param>
public sealed class DescriptionRemarks(params IReadOnlyList<IDescriptionItem> descriptions) : IRootDescriptionItem
{
    /// <inheritdoc />
    public void ToDescription(ref SourceBuilder builder)
    {
        if (descriptions.Count == 0)
        {
            return;
        }

        builder.AppendLine("/// <remarks>");
        descriptions.ToDescription(ref builder);
        builder.AppendLine("/// </remarks>");
    }
}