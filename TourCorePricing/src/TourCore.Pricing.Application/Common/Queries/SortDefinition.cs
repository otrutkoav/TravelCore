using System.Linq.Expressions;
namespace TourCore.Pricing.Application.Common.Queries;
public sealed record SortExpression<TEntity>(string Name, LambdaExpression Expression);
public sealed class SortDefinition<TEntity>
{
    private readonly IReadOnlyDictionary<string, LambdaExpression> _expressions;
    public SortDefinition(IEnumerable<SortExpression<TEntity>> expressions, LambdaExpression defaultExpression)
    {
        ArgumentNullException.ThrowIfNull(expressions);
        DefaultExpression = defaultExpression ?? throw new ArgumentNullException(nameof(defaultExpression));
        _expressions = expressions.ToDictionary(x => x.Name, x => x.Expression, StringComparer.OrdinalIgnoreCase);
    }
    public LambdaExpression DefaultExpression { get; }
    public bool Contains(string? name) => string.IsNullOrWhiteSpace(name) || _expressions.ContainsKey(name);
    public LambdaExpression Resolve(string? name) => string.IsNullOrWhiteSpace(name) ? DefaultExpression : _expressions.TryGetValue(name, out var value) ? value : DefaultExpression;
}
