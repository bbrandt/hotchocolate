using HotChocolate.Fusion.Logging;
using HotChocolate.Fusion.Options;

namespace HotChocolate.Fusion;

// Upgrading the composer from 16.7 to 16.8 removes ApplyPolicy from the composed schema of
// Hot Chocolate source schemas that use @authorize, so schema validation against a stage
// composed by 16.7 reports "Type system member ApplyPolicy was removed."
public sealed class AuthorizeApplyPolicyReproTests
{
    [Fact]
    public void Compose_Should_KeepApplyPolicy_When_SourceSchemaUsesAuthorize()
    {
        // arrange
        var composer = new SchemaComposer(
            [
                new SourceSchemaText(
                    "A",
                    """
                    type Query {
                      product(id: Int!): Product
                    }

                    type Product @authorize(apply: VALIDATION, policy: "ProductView") {
                      id: Int!
                      cost: Float @authorize(policy: "CostView")
                    }

                    "Defines when a policy shall be executed."
                    enum ApplyPolicy {
                      "Before the resolver was executed."
                      BEFORE_RESOLVER
                      "After the resolver was executed."
                      AFTER_RESOLVER
                      "The policy is applied in the validation step before the execution."
                      VALIDATION
                    }

                    directive @authorize(
                      apply: ApplyPolicy! = BEFORE_RESOLVER
                      policy: String
                      roles: [String!]
                    ) repeatable on OBJECT | FIELD_DEFINITION
                    """)
            ],
            new SchemaComposerOptions(),
            new CompositionLog());

        // act
        var result = composer.Compose();

        // assert
        Assert.True(result.IsSuccess);
        Assert.True(
            result.Value.Types.ContainsName("ApplyPolicy"),
            "The composed schema no longer contains ApplyPolicy.");
    }
}
