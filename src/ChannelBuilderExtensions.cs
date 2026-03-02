using Faactory.Channels;
using Faactory.Channels.Correlation;

#pragma warning disable IDE0130
namespace Microsoft.Extensions.DependencyInjection;
#pragma warning restore IDE0130

public static class ChannelBuilderCorrelationExtensions
{
    /// <summary>
    /// Adds correlation support to the channel being built.
    /// </summary>
    public static IChannelBuilder AddCorrelation( this IChannelBuilder builder )
    {
        ArgumentNullException.ThrowIfNull( builder );

        builder.Services.AddKeyedScoped<IChannelResponseRegistry, ChannelResponseRegistry>( builder.Name );

        builder.AddChannelService<CorrelationChannelService>();

        return builder;
    }
}
