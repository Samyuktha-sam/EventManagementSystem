namespace Cin7.Eventz.Business
{
    /// <summary>
    /// Author : Pooja Malagala
    /// Date : 07/10/2024
    /// Description : All the stored procedures including get, search, save and delete 
    /// </summary>
    public struct StoredProcedures
    {
        #region " Stored Procedures "

        public const string EventGetById = "EventGetById";
        public const string CommonDelete = "Delete";
        public const string EventGetAll = "EventGetAll";
        public const string EventSearch = "EventSearch";
        public const string EventSave = "EventSave";
        public const string EventDelete = "EventDelete";
        public const string EventTypeGetById = "EventTypeGetById";
        public const string EventTypeSave = "EventTypeSave";
        public const string EventVendorGetByEventId = "EventVendorGetByEventId";
        public const string EventVendorSave = "EventVendorSave";
        public const string ModuleGetById = "ModuleGetById";
        public const string ModuleSave = "ModuleSave";
        public const string ModuleDelete = "ModuleDelete";
        public const string ResourceGetById = "ResourceGetById";
        public const string ResourceSave = "ResourceSave";
        public const string UserEventGetByEventId = "UserEventGetByEventId";
        public const string UserEventSave = "UserEventSave";
        public const string UserGroupModuleGetByModuleId = "UserGroupModuleGetByModuleId";
        public const string UserGroupModuleSave = "UserGroupModuleSave";
        public const string UserGroupGetById = "UserGroupGetById";
        public const string UserGroupSave = "UserGroupSave";
        public const string UserGetById = "UserGetById";
        public const string UserGetByEmail = "UserGetByEmail";
        public const string UserGetAll = "UserGetAll";
        public const string UserSearch = "UserSearch";
        public const string UserSave = "UserSave";
        public const string UserTypeGetById = "UserTypeGetById";
        public const string UserTypeSave = "UserTypeSave";
        public const string VendorGetById = "VendorGetById";
        public const string VendorGetAll = "VendorGetAll";
        public const string VendorSearch = "VendorSearch";
        public const string VendorSave = "VendorSave";
        public const string VendorDelete = "VendorDelete";
        public const string VendorTypeGetById = "VendorTypeGetById";
        public const string VendorTypeSave = "VendorTypeSave";
        public const string EventVenueGetAll = "EventVenueGetAll";
        public const string EventsOrderByDate = "EventsOrderByDate";
        public const string VendorNamesGetAll = "VendorNamesGetAll";
        public const string EventTypeNamesGetAll = "EventTypeNamesGetAll";
        public const string VendorTypeNamesGetAll = "VendorTypeNamesGetAll";
        public const string UserResetPassword = "UserResetPassword";
        public const string EventNamesGetAll = "EventNamesGetAll";

        #endregion
    }
}