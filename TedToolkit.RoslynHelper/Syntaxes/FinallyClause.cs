// -----------------------------------------------------------------------
// <copyright file="FinallyClause.cs" company="TedToolkit">
// Copyright (c) TedToolkit. All rights reserved.
// Licensed under the MIT license. See LICENSE file in the project root for full license information.
// </copyright>
// -----------------------------------------------------------------------

namespace TedToolkit.RoslynHelper.Syntaxes;

/// <summary>
/// The `finally` clause.
/// </summary>
public sealed class FinallyClause :
    IStatementOwner,
    IToCode
{
    /// <inheritdoc/>
    public List<IStatement> Statements
    {
        get
        {
            return field ??= [];
        }
    }

    /// <inheritdoc/>
    public void ToCode(ref SourceBuilder builder)
    {
        builder.Append("finally");
        this.AddStatementsNoSkip(ref builder);
    }
}