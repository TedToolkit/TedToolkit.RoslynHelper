// -----------------------------------------------------------------------
// <copyright file="InvocationExpression.cs" company="TedToolkit">
// Copyright (c) TedToolkit. All rights reserved.
// Licensed under the MIT license. See LICENSE file in the project root for full license information.
// </copyright>
// -----------------------------------------------------------------------

namespace TedToolkit.RoslynHelper.Syntaxes;

/// <summary>
/// The Invocation expression.
/// </summary>
/// <param name="member">the member.</param>
public sealed class InvocationExpression(IExpression member) :
    IArguments,
    IExpression
{
    /// <inheritdoc />
    public List<Argument> Arguments
    {
        get
        {
            return field ??= [];
        }
    }

    /// <inheritdoc />
    public void ToCode(ref SourceBuilder builder)
    {
        member.ToCode(ref builder);
        this.AddArgumentsNoSkip(ref builder);
    }

    /// <inheritdoc />
    public void ToCref(ref SourceBuilder builder)
    {
        ToCode(ref builder);
    }
}