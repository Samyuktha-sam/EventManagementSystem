/**************************************************
 *                     Proxy Classes              *
 **************************************************/
//#region " Event "

/**
 * Description : A data transfer object that maps properties from an Event to encapsulate and structure event-related data for use in the application.
 */

class EventProxy
{
    constructor(Event)
    {
        this.Id = Event.Id; 
        this.Name = Event.Name;
        this.Venue = Event.Venue; 
        this.Agenda = Event.Agenda || null; 
        this.Description = Event.Description || null; 
        this.StartDateTime = new Date(Event.StartDateTime); 
        this.EndDateTime = new Date(Event.EndDateTime); 
        this.Status = Event.Status; 
    }

    /**
     * returns the StartDateTime formatted as a string in "YYYY-MM-DD HH " format.
     */
    FormattedStartDateTime()
    {
        return this.StartDateTime.toISOString().slice(0, 16).replace("T", " ");
    }

    /**
     * returns the EndDateTime formatted as a string in "YYYY-MM-DD HH " format.
     */
    FormattedEndDateTime() 
    {
        return this.EndDateTime.toISOString().slice(0, 16).replace("T", " ");
    }

    /**
     * calculates and returns the duration of the event in hours as a formatted string.
     */
    EventDuration()
    {
        const Duration = (this.EndDateTime - this.StartDateTime) / (1000 * 60 * 60); 
        return `${Duration} hours`;
    }
}

//#endregion  

//#region " EventType "

/**
 * Description : A data transfer object that maps properties from an Event Type to encapsulate and structure event type related data for use in the application.
 */
class EventTypeProxy
{
    constructor(EventType)
    {
        this.Id = EventType.Id;
        this.Name = EventType.Name;
        this.Description = EventType.Description
    }
}

//#endregion

//#region " Module "

/**
 * Description : A data transfer object that maps properties from a Module to encapsulate and structure module-related data for use in the application.
 */
class ModuleProxy
{
    constructor(Module)
    {
        this.Id = Module.Id;
        this.Name = Module.Name;
    }
}

//#endregion

//#region " Resource "

/**
 * Description : A data transfer object that maps properties from a Resource to encapsulate and structure resource-related data for use in the application.
 */
class ResourceProxy
{
    constructor(Resource)
    {
        this.Id = Resource.Id;
        this.Name = Resource.Name;
    }
}

//#endregion

//#region " User "

/**
 * Description : A data transfer object that maps properties from a User to encapsulate and structure user-related data for use in the application.
 */
class UserProxy
{
    constructor(User)
    {
        this.Id = User.Id;
        this.FirstName = User.FirstName;
        this.LastName = User.LastName;
        this.Email = User.Email;
        this.Password = User.Password;
    }

    /**
    * Returns the full name of the user by combining the first name and last name.
    */
    FullName()
    {
        return `${this.firstName} ${this.lastName}`;
    }

    /**
     * Returns the user's password as a masked string of asterisks (*) with the same length as the original password.
    */
    MaskedPassword()
    {
        return '*'.repeat(this.password.length);
    }

    /**
     * Returns a summary of the user, including their ID, full name, email, and group.
     */
    UserSummary()
    {
        return `ID: ${this.id}, Name: ${this.getFullName()}, Email: ${this.email}, Group: ${this.getGroupName()}`;
    }

    /**
     * Checks whether the user's email ends with "@cin7.com", indicating it's a Cin7 email address.
     */
    IsCin7Email()
    {
        return this.email?.toLowerCase().endsWith('@cin7.com') || false;
    }
}

//#endregion

//#region " UserGroup "

/**
* Description : A data transfer object that maps properties from a UserGroup to encapsulate and structure user group-related data for use in the application.
*/
class UserGroupProxy
{
    constructor(UserGroup)
    {
        this.Id = UserGroup.Id;
        this.Name = UserGroup.Name;
    }
}

//#endregion

//#region " UserType "

/**
* Description : A data transfer object that maps properties from a UserType to encapsulate and structure user type-related data for use in the application.
*/
class UserTypeProxy
{
    constructor(UserType)
    {
        this.Id = UserType.Id;
        this.Name = UserType.Name;
    }
}

//#endregion

//#region " Vendor "

/**
* Description : A data transfer object that maps properties from a Vendor to encapsulate and structure vendor-related data for use in the application.
*/
class VendorProxy
{
    constructor(Vendor)
    {
        this.Id = Vendor.Id;
        this.Name = Vendor.Name;
        this.Email = Vendor.Email;
        this.ContactNumber = Vendor.ContactNumber;
    }
}

//#endregion

//#region " VendorType "

/**
* Description : A data transfer object that maps properties from a Vendor Type to encapsulate and structure vendor type-related data for use in the application.
*/
class VendorTypeProxy
{
    constructor(VendorType)
    {
        this.Id = Vendor.Id;
        this.Name = Vendor.Name;
    }
}

//#endregion