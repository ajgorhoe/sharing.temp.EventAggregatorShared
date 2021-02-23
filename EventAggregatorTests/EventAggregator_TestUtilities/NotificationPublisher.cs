using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using IG.Lib.Events;

namespace IG.Tests.Events
{

    public interface ITestPublisher<TSender, TEventArgs>
    {
        void PublishNotification(TEventArgs eventArgs);
    }

    public class TestPublisherBase<TSender, TEventArgs>: GlobalyIdentifiable, ITestPublisher<TSender, TEventArgs>
        where TSender : class
    {

        public TestPublisherBase(IEventAggregatorGeneric eventAggregator)
        {
            EventAggregator = eventAggregator;
        }

        public IEventAggregatorGeneric EventAggregator { get; set; }

        void PublishNotification(TSender sender, TEventArgs eventArgs)
        {
            // TODO
            //EventAggregator.PublishNotification<TSender, TEventArgs, object>
            throw new NotImplementedException();
        }

        void ITestPublisher<TSender, TEventArgs>.PublishNotification(TEventArgs eventArgs)
        {
            throw new NotImplementedException();
        }
    }

    /// <summary>Derived form <see cref="INotificationSubscriber{TSender, TEventArgs}"/>, represent objects containing
    /// subscribable event handlers where the sender parameter is by convention of plain <see cref="object"/> type, normally
    /// used for groups of notifications sent from broader types of objects.</summary>
    /// <typeparam name="TEventArgs">Type of event data parameterr of events (notifications).</typeparam>
    public interface INotificationPublisher<TEventArgs> : INotificationSubscriber<object, TEventArgs>
    { }


}
