// Copyright (c) Igor Grešovnik (2008 - present); Investigative Generic Library's experimentation project.

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IG.Lib.Events
{

    public class NotificationFilter<TSender, TEventArgs, TFilterData> : INotificationFilter<TSender, TEventArgs, TFilterData>
        where TSender : class
        where TFilterData: class
    {

        public NotificationFilter(NotificationFilterDelegate<TSender, TEventArgs, TFilterData> filterDelegate)
        {
            FilterDelegate = filterDelegate;
        }

        public NotificationFilter(INotificationFilter<TSender, TEventArgs, TFilterData> filterObject)
        {
            FilterObject = filterObject;
        }

        protected virtual NotificationFilterDelegate<TSender, TEventArgs, TFilterData> FilterDelegate { get; private set; }

        protected virtual INotificationFilter<TSender, TEventArgs, TFilterData> FilterObject { get; private set; }

        public virtual bool Matches(TSender sender, TEventArgs eventArgs, TFilterData filterData)
        {
            if (FilterObject != null)
            {
                if (FilterDelegate != null)
                {
                    throw new InvalidOperationException("Both notification filter object and delegate are specified, do not know which one to use.");
                }
                return FilterObject.Matches(sender, eventArgs, filterData);
            }
            if (FilterDelegate != null)
            {
                return FilterDelegate(sender, eventArgs, filterData);
            }
            throw new InvalidOperationException("Neither notification filter nor filter delegate is specified.");
        }

    }

    public class NotificationFilter<TEventArgs, TFilterData>: NotificationFilter<object, TEventArgs, TFilterData>, 
            INotificationFilter<TEventArgs, TFilterData>
        where TFilterData: class
    {

        public NotificationFilter(NotificationFilterDelegate<object, TEventArgs, TFilterData> filterDelegate): base(filterDelegate)
        {  }

        public NotificationFilter(INotificationFilter<object, TEventArgs, TFilterData> filterObject): base(filterObject)
        { }

    }





}
