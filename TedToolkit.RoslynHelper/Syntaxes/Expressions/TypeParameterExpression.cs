// -----------------------------------------------------------------------
// <copyright file="TypeParameterExpression.cs" company="TedToolkit">
// Copyright (c) TedToolkit. All rights reserved.
// Licensed under the MIT license. See LICENSE file in the project root for full license information.
// </copyright>
// -----------------------------------------------------------------------

namespace TedToolkit.RoslynHelper.Syntaxes;

/// <summary>
/// The type param Expression.
/// </summary>
/// <param name="expression">expression.</param>
/// <param name="types">the types.</param>
public sealed class TypeParameterExpression(IExpression expression, params DataType[] types) :
    IExpression
{
    /// <inheritdoc />
    public void ToCode(ref SourceBuilder builder)
    {
        expression.ToCode(ref builder);
        if (types.Length is 0)
        {
            return;
        }

        builder.Append('<');
        var isNotStart = false;
        foreach (var type in types)
        {
            if (isNotStart)
            {
                builder.Append(", ");
            }

            type.ToCode(ref builder);
            isNotStart = true;
        }

        builder.Append('>');
    }

    /// <inheritdoc />
    public void ToCref(ref SourceBuilder builder)
    {
        expression.ToCode(ref builder);
        if (types.Length is 0)
        {
            return;
        }

        builder.Append('{');
        var isNotStart = false;
        foreach (var type in types)
        {
            if (isNotStart)
            {
                builder.Append(", ");
            }

            type.ToCode(ref builder);
            isNotStart = true;
        }

        builder.Append('}');
    }
}