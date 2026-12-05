namespace SCMS.Api.Models;

public enum FeedbackType
{
    Feedback = 0,
    Complaint = 1
}

public enum FeedbackCategory
{
    Product = 0,
    Service = 1,
    Staff = 2,
    Pricing = 3,
    Delivery = 4,
    Other = 5
}

public enum FeedbackStatus
{
    Open = 0,
    InProgress = 1,
    Resolved = 2,
    Closed = 3
}

public enum FollowUpPriority
{
    Low = 0,
    Medium = 1,
    High = 2,
    Urgent = 3
}

public enum FollowUpStatus
{
    Pending = 0,
    InProgress = 1,
    Completed = 2,
    Cancelled = 3
}