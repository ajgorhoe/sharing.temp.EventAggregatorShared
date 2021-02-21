// Copyright (c) Igor Grešovnik (2008 - present); Investigative Generic Library's experimentation project.

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IG.Lib.Events
{
    public class NotificationSubscription<TSender, TEventArgs, TFilterData> : INotificationSubscription<TSender, TEventArgs, TFilterData>
        where TSender : class
        where TFilterData : class
    {

        public NotificationSubscription(INotificationSubscriber<TSender, TEventArgs> notificationSubscriber, 
            INotificationFilter<TSender, TEventArgs, TFilterData> notificationFilter = null)
        {
            Subscriber = notificationSubscriber;
            Filter = notificationFilter;
        }

        public INotificationSubscriber<TSender, TEventArgs> Subscriber { get; protected set; }

        public INotificationFilter<TSender, TEventArgs, TFilterData> Filter { get; protected set; }

    }

}
