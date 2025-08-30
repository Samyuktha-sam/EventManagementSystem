/****************************************************************
 *                          Login                               *
 ****************************************************************/
class Login {
    constructor() {
    }

    Render(Container) {
        let DivLogin = new Div("DivLogin");

        let DivLoginHeadingSection = new Div("DivLoginHeadingSection");

        let HeadTitle = new Heading1("CIN7 Eventz");
        HeadTitle.id = "DivLoginHeadingTitle";

        let HeadSubTitle = new Heading4("Unifying Events, Elevating Experiences");
        HeadSubTitle.id = "DivHeadWelcomeSubTitle";

        DivLoginHeadingSection.appendChild(HeadTitle);
        DivLoginHeadingSection.appendChild(HeadSubTitle);

        DivLogin.appendChild(DivLoginHeadingSection);

        let DivFormLogin = new Div("DivFormLogin");

        let WelcomeTitle = new Heading2("Welcome To CIN7 Eventz");
        WelcomeTitle.id = "WelcomeTitleLogin";

        let WelcomeSubTitle = new Heading4("Unifying Events, Elevating Experiences");
        WelcomeSubTitle.id = "DivHeadWelcomeSubTitle";

        let LblUsername = new Label("LblUsername");
        LblUsername.textContent = "Email";
        let TxtUsername = new TextBox(
            "Email",
            "",
            [new Attribute("placeholder", "Enter your Email")],
            [new ValidationRuleRequired(), new ValidationRuleCin7Email()]
        );

        let DivCellUsername = new Div(undefined, "col-6");
        DivCellUsername.appendChild(LblUsername);

        let DivCellUsernameTextbox = new Div(undefined, "col-6");
        DivCellUsernameTextbox.appendChild(TxtUsername);

        let DivRowUsername = new Div(undefined, "row");
        DivRowUsername.appendChild(DivCellUsername);
        DivRowUsername.appendChild(DivCellUsernameTextbox);

        let LblPassword = new Label("LblPassword");
        LblPassword.textContent = "Password";
        let DivCellPassword = new Div(undefined, "col-6");
        DivCellPassword.appendChild(LblPassword);

        let TxtPassword = new TextBox(
            "Password",
            "",
            [new Attribute("placeholder", "Enter your Password"), new Attribute("type", "password")],
            [new ValidationRuleRequired(), new ValidationRulePassword(), new ValidationRuleMaxLength(10), new ValidationRuleMinLength(6)]
        );

        let DivCellPasswordTextbox = new Div(undefined, "col-6");
        DivCellPasswordTextbox.appendChild(TxtPassword);

        let DivRowPassword = new Div(undefined, "row");
        DivRowPassword.appendChild(DivCellPassword);
        DivRowPassword.appendChild(DivCellPasswordTextbox);

        let CmdLogin = new Button("Sign In");
        CmdLogin.textContent = "Sign In";

        CmdLogin.onclick = () => {
            const Password = TxtPassword.GetValue();
            const Username = TxtUsername.GetValue();
            if (TxtPassword.IsValid() && TxtUsername.IsValid() && Password.trim() !== "" && Username.trim() !== "") {
                OnLogin(Username, Password);
            }
        };

        DivFormLogin.appendChild(WelcomeTitle);
        DivFormLogin.appendChild(WelcomeSubTitle);
        DivFormLogin.appendChild(DivRowUsername);
        DivFormLogin.appendChild(DivRowPassword);
        DivFormLogin.appendChild(CmdLogin);
        DivLogin.appendChild(DivFormLogin);

        document.getElementById(Container).appendChild(DivLogin);
    }
}

/****************************************************************
 *                       ChangePassword                         *
 ****************************************************************/
class ChangePassword
{
    constructor() { }

    Render(Container)
    {
        let DivChangePassword = new Div("DivChangePassword");
        DivChangePassword.id = "ChangePasswordContainer";

        let HeadingChangePassword = new Heading1("Change Password");
        HeadingChangePassword.id = "ChangePasswordHeading";
        DivChangePassword.appendChild(HeadingChangePassword);

        let FormChangePassword = new Div("FormChangePassword");
        FormChangePassword.id = "ChangePasswordForm";

        let LblEmail = new Label("LblEmail");
        LblEmail.id = "EmailLabel";
        LblEmail.textContent = "Email";

        let TxtEmail = new TextBox(
            "ChangePasswordEmail",
            "",
            [new Attribute("placeholder", "Enter your email")],
            [new ValidationRuleRequired(), new ValidationRuleCin7Email()]
        );
        TxtEmail.id = "EmailInput";

        let DivRowEmail = new Div(undefined, "RowEmail");
        DivRowEmail.id = "ChangePasswordRowEmail";
        DivRowEmail.appendChild(LblEmail);
        DivRowEmail.appendChild(TxtEmail);

        let LblCurrentPassword = new Label("LblCurrentPassword");
        LblCurrentPassword.id = "CurrentPasswordLabel";
        LblCurrentPassword.textContent = "Current Password";

        let TxtCurrentPassword = new TextBox(
            "CurrentPassword",
            "",
            [new Attribute("placeholder", "Enter current password")],
            [new ValidationRuleRequired(), new ValidationRulePassword(), new ValidationRuleMaxLength(10), new ValidationRuleMinLength(6)]
        );
        TxtCurrentPassword.id = "CurrentPasswordInput";

        let DivRowCurrentPassword = new Div(undefined, "RowCurrentPassword");
        DivRowCurrentPassword.id = "ChangePasswordRowCurrentPassword";
        DivRowCurrentPassword.appendChild(LblCurrentPassword);
        DivRowCurrentPassword.appendChild(TxtCurrentPassword);

        let LblNewPassword = new Label("LblNewPassword");
        LblNewPassword.id = "NewPasswordLabel";
        LblNewPassword.textContent = "New Password";

        let TxtNewPassword = new TextBox(
            "NewPassword",
            "",
            [new Attribute("placeholder", "Enter your new password")],
            [new ValidationRuleRequired(), new ValidationRulePassword(), new ValidationRuleMaxLength(10), new ValidationRuleMinLength(6)]
        );
        TxtNewPassword.id = "NewPasswordInput";

        let DivRowNewPassword = new Div(undefined, "RowNewPassword");
        DivRowNewPassword.id = "ChangePasswordRowNewPassword";
        DivRowNewPassword.appendChild(LblNewPassword);
        DivRowNewPassword.appendChild(TxtNewPassword);

        let LblConfirmPassword = new Label("LblConfirmPassword");
        LblConfirmPassword.id = "ConfirmPasswordLabel";
        LblConfirmPassword.textContent = "Confirm Password";

        let TxtConfirmPassword = new TextBox(
            "ConfirmPassword",
            "",
            [new Attribute("placeholder", "Confirm new password")],
            [
                new ValidationRuleRequired(),
                new ValidationRulePassword(),
                new ValidationRuleMaxLength(10),
                new ValidationRuleMinLength(6),
                new ValidationRulePasswordMatch("NewPassword"),
            ]
        );
        TxtConfirmPassword.id = "ConfirmPasswordInput";

        let DivRowConfirmPassword = new Div(undefined, "RowConfirmPassword");
        DivRowConfirmPassword.id = "ResetPasswordRowConfirmPassword";
        DivRowConfirmPassword.appendChild(LblConfirmPassword);
        DivRowConfirmPassword.appendChild(TxtConfirmPassword);

        let DivButtonRow = new Div(undefined, "RowButtons");
        DivButtonRow.id = "ChangePasswordButtonRow";

        let CmdReset = new Button("Reset");
        CmdReset.id = "ChangePasswordResetButton";
        CmdReset.textContent = "Reset";

        DivButtonRow.appendChild(CmdReset);

        CmdReset.onclick = () =>
        {
            const Email = TxtEmail.GetValue();
            const CurrentPassword = TxtCurrentPassword.GetValue();
            const NewPassword = TxtNewPassword.GetValue();

            if (
                TxtEmail.IsValid() &&
                TxtCurrentPassword.IsValid() &&
                TxtNewPassword.IsValid() &&
                Email.trim() !== "" &&
                CurrentPassword.trim() !== "" &&
                NewPassword.trim() !== ""
            )
            {
                OnChangePassword(Email, CurrentPassword, NewPassword);
            } else
            {
                alert("Please fill out all fields correctly.");
            }
        };

        FormChangePassword.appendChild(DivRowEmail);
        FormChangePassword.appendChild(DivRowCurrentPassword);
        FormChangePassword.appendChild(DivRowNewPassword);
        FormChangePassword.appendChild(DivRowConfirmPassword);
        FormChangePassword.appendChild(DivButtonRow);

        DivChangePassword.appendChild(FormChangePassword);

        document.getElementById(Container).appendChild(DivChangePassword);
    }
}

/****************************************************************
 *                         EventPopup                           *
 ****************************************************************/
class EventPopup {
    constructor() {
    }

    Render(Container, OnSubmitClick, OnCancelClick, IsEdit, Id)
    {
        const Request = new RequestHandler("http://localhost:88/Cin7.Eventz.API");
        let DivEventPopup = new Div("DivEventPopup");

        let DivEventHeadingSection = new Div("DivEventHeadingSection");
        let HeadTitle = new Heading1("Event Management Details");
        HeadTitle.id = "DivEventHeadingTitle";
        DivEventHeadingSection.appendChild(HeadTitle);
        DivEventPopup.appendChild(DivEventHeadingSection);

        let DivFormEvent = new Div("DivFormEvent");

        let DivRowEventNameCategory = new Div(undefined, "row");

        let LblEventName = new Label("LblEventName");
        LblEventName.textContent = "Event Name";
        let TxtEventName = new TextBox(
            "EventName",
            "",
            [],
            [new ValidationRuleRequired()]
        );

        let LblEventCategory = new Label("LblEventCategory");
        LblEventCategory.textContent = "Event Category";

        let DrpEventCategory = new Select("EventCategory", "", []);
        Request.Get("/eventtype/name")
            .then(Response =>
            {
                Response.Data.forEach((Category) =>
                {
                    DrpEventCategory.AddOption(new SelectItem(Category.Id, Category.Name));
                });
            })
            .catch(Error => console.log(Error));

        DivRowEventNameCategory.appendChild(LblEventName);
        DivRowEventNameCategory.appendChild(TxtEventName);
        DivRowEventNameCategory.appendChild(LblEventCategory);
        DivRowEventNameCategory.appendChild(DrpEventCategory);

        let DivRowTime = new Div(undefined, "row");

        let LblStartTime = new Label("LblStartTime");
        LblStartTime.textContent = "Start Time";
        let TxtStartTime = new TextBox(
            "StartTime",
            "",
            [new Attribute("type", "datetime-local")],
            [new ValidationRuleRequired()]
        );

        let LblEndTime = new Label("LblEndingTime");
        LblEndTime.textContent = "End Time";
        let TxtEndTime = new TextBox(
            "EndTime",
            "",
            [new Attribute("type", "datetime-local")],
            [new ValidationRuleRequired()]
        );

        DivRowTime.appendChild(LblStartTime);
        DivRowTime.appendChild(TxtStartTime);
        DivRowTime.appendChild(LblEndTime);
        DivRowTime.appendChild(TxtEndTime);

        let DivRowVenueVendor = new Div(undefined, "row");

        let LblVenue = new Label("LblVenuepop");
        LblVenue.textContent = "Venue";
        let DrpVenue = new Select("Venue", "", []);
        Request.Get("/event/venue")
            .then(Response =>
            {
                Response.Data.forEach((Venue) =>
                {
                    DrpVenue.AddOption(new SelectItem(Venue.Id, Venue.Venue));
                });
            })
            .catch(Error => console.log(Error));

        let LblVendor = new Label("LblVendor");
        LblVendor.textContent = "Vendor";
        let DrpVendor = new Select("Vendor", "", []);
        Request.Get("/vendor/name")
            .then(Response =>
            {
                Response.Data.forEach((Vendor) =>
                {
                    DrpVendor.AddOption(new SelectItem(Vendor.Id, Vendor.Name));
                });
            })
            .catch(Error => console.log(Error));

        DivRowVenueVendor.appendChild(LblVenue);
        DivRowVenueVendor.appendChild(DrpVenue);
        DivRowVenueVendor.appendChild(LblVendor);
        DivRowVenueVendor.appendChild(DrpVendor);

        if (IsEdit) {
            Request.Get(`/event/${Id}`)
                .then((Response) => {
                    TxtEventName.SetValue(Response.Data.Name)
                    TxtEndTime.SetValue(Response.Data.EndDateTime)
                    TxtStartTime.SetValue(Response.Data.StartDateTime)
                    document.getElementById("EventCategory").SetValue(Response.Data.TypeId)
                    document.getElementById("Venue").SetText(Response.Data.Venue)
                    document.getElementById("Vendor").SetValue(Response.Data.VendorId[0])
                })
                .catch((e) => {
                    console.error(e);
                })
        }

        let DivRowButtons = new Div(undefined, "row");
        let CmdSubmit = new Button("submit");
        CmdSubmit.textContent = "Save";
        CmdSubmit.onclick = () =>
        {
            const EventName = TxtEventName.GetValue();
            const EventCategory = DrpEventCategory.GetValue();
            const StartTime = TxtStartTime.GetValue();
            const EndTime = TxtEndTime.GetValue();
            const Venue = DrpVenue.GetText();
            const Vendor = DrpVendor.GetValue();

            const IsValid = TxtEventName.IsValid()
                && TxtStartTime.IsValid()
                && TxtEndTime.IsValid()
                && EventName !== ""
                && EventCategory !== ""
                && StartTime !== ""
                && EndTime !== ""
                && Venue !== ""
                && Vendor !== "";

            if (IsValid)
                OnSubmitClick(IsEdit ? Id : 0, EventName, EventCategory, StartTime, EndTime, Venue, Vendor);
        };

        let CmdCancel = new Button("Cancel");
        CmdCancel.textContent = "Cancel";
        CmdCancel.onclick = OnCancelClick;

        DivRowButtons.appendChild(CmdSubmit);
        DivRowButtons.appendChild(CmdCancel);

        DivFormEvent.appendChild(DivRowEventNameCategory);
        DivFormEvent.appendChild(DivRowTime);
        DivFormEvent.appendChild(DivRowVenueVendor);
        DivFormEvent.appendChild(DivRowButtons);

        DivEventPopup.appendChild(DivFormEvent);

        document.getElementById(Container).appendChild(DivEventPopup);
    }
}

/****************************************************************
 *                        VendorPopup                           *
 ****************************************************************/
class VendorPopup {
    constructor() {

    }

    Render(Container, OnSubmitClick, OnCancelClick, IsEdit, Id) {
        const Request = new RequestHandler("http://localhost:88/Cin7.Eventz.API");
        let DivVendorPopup = new Div("DivVendorPopup");

        let DivVendorHeadingSection = new Div("DivVendorHeadingSection");
        let HeadTitle = new Heading1("Vendor Details");
        HeadTitle.id = "DivVendorHeadingTitle";
        DivVendorHeadingSection.appendChild(HeadTitle);
        DivVendorPopup.appendChild(DivVendorHeadingSection);

        let DivFormVendor = new Div("DivFormVendor");

        let LblVendorName = new Label("LblVendorName");
        LblVendorName.textContent = "Vendor Name";
        let TxtVendorName = new TextBox(
            "VendorName",
            "",
            [new Attribute("placeholder", "VendorName")],
            [new ValidationRuleRequired()]
        );

        let DivRowVendorName = new Div(undefined, "row");
        DivRowVendorName.appendChild(LblVendorName);
        DivRowVendorName.appendChild(TxtVendorName);

        let DivRowVendorType = new Div(undefined, "row");

        Request.Get("/vendortype/name")
            .then((Response) => CreateVendorTypeSelect(Response))
            .catch((Error) => console.log(Error));

        function CreateVendorTypeSelect(Response) {
            let VendorTypeOptions = [];
            Response.Data.forEach((VendorType) => {
                VendorTypeOptions.push(new SelectItem(VendorType.Id, VendorType.Name));
            });

            let LblVendorType = new Label("LblVendorType");
            LblVendorType.textContent = "Vendor Type";

            let DrpVendorType = new Select("VendorType", "", VendorTypeOptions);

            DivRowVendorType.appendChild(LblVendorType);
            DivRowVendorType.appendChild(DrpVendorType);
        }

        let LblContactNumber = new Label("LblContactNumber");
        LblContactNumber.textContent = "Contact Number";
        let TxtContactNumber = new TextBox(
            "ContactNumber",
            "",
            [new Attribute("placeholder", "+94")],
            [new ValidationRuleRequired(), new ValidationRulePhoneNumber()]
        );

        let DivRowContactNumber = new Div(undefined, "row");
        DivRowContactNumber.appendChild(LblContactNumber);
        DivRowContactNumber.appendChild(TxtContactNumber);

        let LblEmail = new Label("LblEmail");
        LblEmail.textContent = "Email";
        let TxtEmail = new TextBox(
            "EmailPopup",
            "",
            [new Attribute("placeholder", "Enter Email")],
            [new ValidationRuleRequired(), new ValidationRuleEmail()]
        );

        let DivRowEmail = new Div(undefined, "row");
        DivRowEmail.appendChild(LblEmail);
        DivRowEmail.appendChild(TxtEmail);

        let LblDetails = new Label("LblDetails");
        LblDetails.textContent = "Details";
        let TxtDetails = new TextArea(
            "Details",
            "",
            [new Attribute("placeholder", "Enter any description")]
        );

        let DivRowDetails = new Div(undefined, "row");
        DivRowDetails.appendChild(LblDetails);
        DivRowDetails.appendChild(TxtDetails);

        let CmdSubmit = new Button("submit");
        CmdSubmit.textContent = "Save";

        let CmdCancel = new Button("Cancel");
        CmdCancel.textContent = "Cancel";

        if (IsEdit) {
            Request.Get(`/vendor/${Id}`)
                .then((Response) => {
                    TxtEmail.SetValue(Response.Data.Email)
                    TxtContactNumber.SetValue(Response.Data.ContactNumber)
                    TxtVendorName.SetValue(Response.Data.Name)
                    TxtDetails.SetValue(Response.Data.Details)
                    document.getElementById("VendorType").SetValue(Response.Data.TypeId)
                })
                .catch((e) => {
                    console.error(e);
                })
        }

        CmdSubmit.onclick = () => {
            const VendorName = TxtVendorName.GetValue();
            const VendorType = document.getElementById("VendorType").GetValue();
            const ContactNumber = TxtContactNumber.GetValue();
            const Email = TxtEmail.GetValue();
            const Details = TxtDetails.GetValue();
            TxtEmail.IsValid()
            TxtVendorName.IsValid()

            const IsValid = TxtContactNumber.IsValid()
                && TxtEmail.IsValid()
                && TxtVendorName.IsValid()
                && VendorName.trim() !== ""
                && VendorType.trim() !== ""
                && ContactNumber.trim() !== ""
                && Email.trim() !== "";

            if (IsValid) {
                OnSubmitClick(IsEdit? Id:0, VendorName, VendorType, ContactNumber, Email, Details)
            }
        }

        CmdCancel.onclick = OnCancelClick;

        let DivRowButtons = new Div(undefined, "row");
        DivRowButtons.appendChild(CmdSubmit);
        DivRowButtons.appendChild(CmdCancel);

        DivFormVendor.appendChild(DivRowVendorName);
        DivFormVendor.appendChild(DivRowVendorType);
        DivFormVendor.appendChild(DivRowContactNumber);
        DivFormVendor.appendChild(DivRowEmail);
        DivFormVendor.appendChild(DivRowDetails);
        DivFormVendor.appendChild(DivRowButtons);

        DivVendorPopup.appendChild(DivFormVendor);

        document.getElementById(Container).appendChild(DivVendorPopup);
    }
}

/***************************************************************
 *                        Header                               *
 ***************************************************************/
class HeaderSection
{
    constructor() { }

    Render(Container)
    {
        let HeaderSection = new Div("header");
        HeaderSection.id = "header";

        let NavigationHeader = new Navigation("navbar");

        let LogoImage = new Imagebox("Logo", "Assets/Images/Logo.png", "logo", "Eventz", "", [], "_self");
        let LogoText = new Heading4("Cin7 Eventz", "LogoTextColor");
        LogoText.id = "logotext";

        let Logo = new Div("logodiv");
        Logo.id = "logodiv";
        Logo.appendChild(LogoImage);
        Logo.appendChild(LogoText);

        let Ul = new List("navbarId", "navbarCss");

        let HomeLink = new ListItem("homeLink", "homeLink");
        let HomeHyperLink = new HyperLink("#home", "Home", "homelink", "homelink");
        HomeLink.appendChild(HomeHyperLink);
        HomeHyperLink.addEventListener('click', () => NavigateTo('home'));

        let EventLink = new ListItem("eventLink", "eventlink");
        let EventHyperLink = new HyperLink("#events", "Events", "eventlink", "eventlink");
        EventLink.appendChild(EventHyperLink);
        EventHyperLink.addEventListener('click', () => NavigateTo('events'));

        let VendorLink = new ListItem("vendorLink", "vendorlink");
        let VendorHyperLink = new HyperLink("#vendors", "Vendors", "vendorlink", "vendorlink");
        VendorLink.appendChild(VendorHyperLink);
        VendorHyperLink.addEventListener('click', () => NavigateTo('vendors'));

        let SettingLink = new ListItem("settingLink", "settinglink");
        let SettingHyperLink = new HyperLink("#settings", "Settings", "settinglink", "settinglink");
        SettingLink.appendChild(SettingHyperLink);
        SettingHyperLink.addEventListener('click', () => NavigateTo('settings'));

        let CmdLogout = new Button("Logout");
        CmdLogout.textContent = "Logout";
        CmdLogout.id = "Logout";
        CmdLogout.addEventListener("click", HandleLogout);

        Ul.appendChild(HomeLink);
        Ul.appendChild(EventLink);
        Ul.appendChild(VendorLink);
        Ul.appendChild(SettingLink);

        NavigationHeader.appendChild(Logo);
        NavigationHeader.appendChild(Ul);

        HeaderSection.appendChild(NavigationHeader);
        HeaderSection.appendChild(CmdLogout);

        document.getElementById(Container).appendChild(HeaderSection);
    }
}

/***************************************************************
 *            Up-Comming Event Section in Home Page             *
 ***************************************************************/
class UpCommingEvents {
    constructor() {
    }

    Render(Container) {
        const Request = new RequestHandler("http://localhost:88/Cin7.Eventz.API");

        let EventData = [];

        Request.Get("/event")
            .then((Response) =>
            {
                if (Response.Success)
                {
                    EventData = Response.Data;                    
                } else
                {
                    alert(Response.Message);
                }
            })
            .catch(() =>
            {
                alert("Failed to fetch event data to Carosel");
            });

        let DivEventContent = new Div("DivEventContent");

        let DivSectionOne = new Div("DivSectionOne");

        setTimeout(() =>
        {
            EventData.forEach((data, Index) =>
            {
                if (Index === 0)
                {
                    let EventName = new Heading1(data.Name);
                    EventName.id = "UpcommingEventName";

                    let EventDescription = new Heading4(data.Description);
                    EventDescription.id = "EventDescription";

                    DivSectionOne.appendChild(EventName);
                    DivSectionOne.appendChild(EventDescription);
                }
            });
        }, 1000);

        let DivDrpEvent = new Div("DivDrpEvent");
        let DrpEvent = new Select("Event", "", []);

        setTimeout(() =>
        {
            EventData.forEach((Event) =>
            {
                DrpEvent.AddOption(new SelectItem(Event.Id, Event.Name));
            });

            DrpEvent.addEventListener("change", () =>
            {
                const selectedEventId = DrpEvent.value;
                const selectedEvent = EventData.find(event => event.Id == selectedEventId);

                if (selectedEvent)
                {
                    populateSectionFour(selectedEvent);

                    document.getElementById("DivSectionFour").scrollIntoView({
                        behavior: "smooth",
                    });
                }
            });

            DivDrpEvent.appendChild(DrpEvent);
            DivSectionOne.appendChild(DivDrpEvent);
        }, 1000);
        
        let DivSectionTwo = new Div("DivSectionTwo");
        let DivCaroselBody = new Div("DivCaroselBody");

        let HeadingCategory = new Heading2("HeadingCategory");
        HeadingCategory.textContent = "Events";

        let DivCarosel = new Div("DivCarosel", "owl-carousel owl-theme owl-carousel-1");
        
        setTimeout(() =>
        {
            EventData.forEach(data =>
            {
                let HeadingItem = new Heading3("HeadingItem" + data.Id, [new Attribute("class", "HeadingItem")]);
                let DivCaroselItem = new Div("DivCaroselItem" + data.Id);
                HeadingItem.textContent = data.Name;

                let ColumnHyperLink = new Div("#HyperLink" + data.Id);
                let EventImageBox = new Imagebox(
                    "EventImageBox" + data.Id,
                    "https://mdbootstrap.com/img/new/fluid/city/018.jpg",
                    [new Attribute("alt", "Image" + data.Id), new Attribute("class", "CaroselImage")]
                );

                let EventName = new Heading4("Event " + data.Id);
                EventName.id = "EventName";

                ColumnHyperLink.appendChild(EventImageBox);
                DivCaroselItem.appendChild(ColumnHyperLink);
                DivCaroselItem.appendChild(HeadingItem);
                DivCarosel.appendChild(DivCaroselItem);
            });  
        }, 1000);

        DivCaroselBody.appendChild(HeadingCategory);
        DivCaroselBody.appendChild(DivCarosel);
        DivSectionTwo.appendChild(DivCaroselBody);

        let DivSectionThree = new Div("DivSectionThree");
        let DivCaroselBodyThree = new Div("DivCaroselBodyThree");

        let HeadingCategoryThree = new Heading2("HeadingCategoryThree");
        HeadingCategoryThree.textContent = "Browse by Month";

        const months = [
            "January", "February", "March", "April", "May",
            "June", "July", "August", "September", "October",
            "November", "December"
        ];

        const images = [
            "http://localhost:88/Cin7.Eventz.Web/Assets/Images/Jan.jpg",
            "http://localhost:88/Cin7.Eventz.Web/Assets/Images/February.jpg",
            "http://localhost:88/Cin7.Eventz.Web/Assets/Images/March.jpg",
            "http://localhost:88/Cin7.Eventz.Web/Assets/Images/April.jpg",
            "http://localhost:88/Cin7.Eventz.Web/Assets/Images/May.jpg",
            "http://localhost:88/Cin7.Eventz.Web/Assets/Images/June.jpg",
            "http://localhost:88/Cin7.Eventz.Web/Assets/Images/July.jpg",
            "http://localhost:88/Cin7.Eventz.Web/Assets/Images/August.jpg",
            "http://localhost:88/Cin7.Eventz.Web/Assets/Images/September.jpg",
            "http://localhost:88/Cin7.Eventz.Web/Assets/Images/October.jpg",
            "http://localhost:88/Cin7.Eventz.Web/Assets/Images/November.jpg",
            "http://localhost:88/Cin7.Eventz.Web/Assets/Images/December.jpg"

        ];

        let DivCaroselThree = new Div("DivCaroselThree", "owl-carousel owl-theme owl-carousel-2");

        months.forEach((Month, Index) =>
        {
            let HeadingItemThree = new Heading3("HeadingItemThree" + (Index + 1), [new Attribute("class", "HeadingItemThree")]);
            let DivCaroselItemThree = new Div("DivCaroselItemThree" + (Index + 1));
            HeadingItemThree.textContent = Month;

            let ColumnHyperLinkThree = new Div("#HyperLinkThree" + (Index + 1), "ColumnHyperLinkThree");
            let EventImageBoxThree = new Imagebox(
                "EventImageBoxThree" + (Index + 1),
                images[Index],
                [new Attribute("alt", "Image for " + Month), new Attribute("class", "CaroselImageThree")]
            );

            let EventNameThree = new Heading4("Event " + (Index + 1));
            EventNameThree.id = "EventNameThree";

            ColumnHyperLinkThree.appendChild(EventImageBoxThree);

            DivCaroselItemThree.appendChild(ColumnHyperLinkThree);
            DivCaroselItemThree.appendChild(HeadingItemThree);

            DivCaroselThree.appendChild(DivCaroselItemThree);
        });

        DivCaroselBodyThree.appendChild(HeadingCategoryThree);
        DivCaroselBodyThree.appendChild(DivCaroselThree);
        DivSectionThree.appendChild(DivCaroselBodyThree);

        let DivSectionFour = new Div("DivSectionFour");        
        
        function populateSectionFour(data)
        {
            let DivSectionFour = document.getElementById("DivSectionFour");
            
            if (!DivSectionFour)
            {
                DivSectionFour = new Div("DivSectionFour");
                document.body.appendChild(DivSectionFour);
            }

            DivSectionFour.innerHTML = "";

            let DivSectionRow = new Div("DivSectionRow");

            let DivSectionCol = new Div("DivSectionCol");
            let DivImage = new Div("DivImage");

            let EventImageBox = new Imagebox(
                "EventImageBox",
                "http://localhost:88/Cin7.Eventz.Web/Assets/Images/Conf.jpg",
                [new Attribute("alt", "Image")]
            );

            DivImage.appendChild(EventImageBox);
            DivSectionCol.appendChild(DivImage);

            let DivSectionColTwo = new Div("DivSectionColTwo");
            let DivImageContent = new Div("DivImageContent");

            let EventTitle = new Heading3(data.Name);
            EventTitle.id = "EventTitle";

            let EventDetailList = new List("EventDetailList");

            let ListItemDate = new ListItem("ListItemDate");
            let DivDateRow = new Div("DivDateRow", "RowEventContent");
            let LblDate = new Label("LblDate");
            LblDate.textContent = "Date :";
            let SpnDate = new Span("SpnDate");
            SpnDate.textContent = new Date(data.StartDateTime).toLocaleDateString('en-US', { day: '2-digit', month: 'long', year: 'numeric' });
            DivDateRow.appendChild(LblDate);
            DivDateRow.appendChild(SpnDate);
            ListItemDate.appendChild(DivDateRow);

            let ListItemStartingTime = new ListItem("ListItemStartingTime");
            let DivStartingTime = new Div("DivStartingTime", "RowEventContent");
            let LblStartingTime = new Label("LblStartingTime");
            LblStartingTime.textContent = "Starting Time :";
            let SpnStartingDate = new Span("SpnStartingDate");
            SpnStartingDate.textContent = new Date(data.StartDateTime).toLocaleTimeString('en-US', { hour: '2-digit', minute: '2-digit', hour12: false });
            DivStartingTime.appendChild(LblStartingTime);
            DivStartingTime.appendChild(SpnStartingDate);
            ListItemStartingTime.appendChild(DivStartingTime);

            let ListItemEndTime = new ListItem("ListItemEndTime");
            let DivEndTime = new Div("DivEndTime", "RowEventContent");
            let LblEndTime = new Label("LblEndTime");
            LblEndTime.textContent = "End Time :";
            let SpnEndDate = new Span("SpnEndDate");
            SpnEndDate.textContent = new Date(data.EndDateTime).toLocaleTimeString('en-US', { hour: '2-digit', minute: '2-digit', hour12: false });
            DivEndTime.appendChild(LblEndTime);
            DivEndTime.appendChild(SpnEndDate);
            ListItemEndTime.appendChild(DivEndTime);

            let ListItemVenue = new ListItem("ListItemVenue");
            let DivVenue = new Div("DivVenue", "RowEventContent");
            let LblVenue = new Label("LblVenue");
            LblVenue.textContent = "Venue :";
            let SpnVenue = new Span("SpnVenue");
            SpnVenue.textContent = data.Venue;
            DivVenue.appendChild(LblVenue);
            DivVenue.appendChild(SpnVenue);
            ListItemVenue.appendChild(DivVenue);

            EventDetailList.appendChild(ListItemDate);
            EventDetailList.appendChild(ListItemStartingTime);
            EventDetailList.appendChild(ListItemEndTime);
            EventDetailList.appendChild(ListItemVenue);

            DivImageContent.appendChild(EventTitle);
            DivImageContent.appendChild(EventDetailList);
            DivSectionColTwo.appendChild(DivImageContent);

            DivSectionRow.appendChild(DivSectionCol);
            DivSectionRow.appendChild(DivSectionColTwo);

            DivSectionFour.appendChild(DivSectionRow);
        }

        DivEventContent.appendChild(DivSectionOne);
        //DivEventContent.appendChild(DivSectionTwo);
        DivEventContent.appendChild(DivSectionThree);
        DivEventContent.appendChild(DivSectionFour);

        document.getElementById(Container).appendChild(DivEventContent);
        $(document).ready(function () {
            //InitializeCarousel('#DivCarosel');
            InitializeCarousel('#DivCaroselThree');
        });
    }
}

/***************************************************************
 *                         Footer                              *
 ***************************************************************/
class FooterSection
{
    constructor()
    {
    }

    Render(Container)
    {
        let FooterSection = new Div("footer");
        FooterSection.id = "footer";
        
        let SocialMediaDiv = new Div("socialMediaDiv");
        SocialMediaDiv.id = "socialMediaDiv";

        let FacebookIcon = new Imagebox("socialIcon", "Assets/Images/Facebook_Icon.png", "socialIcon", "Facebook", "https://www.facebook.com/Cin7online/", [], "_blank");
        let TwitterIcon = new Imagebox("socialIcon", "Assets/Images/Twitter_Icon.png", "socialIcon", "Twitter", "https://x.com/Cin7online/", [], "_blank");
        let InstagramIcon = new Imagebox("socialIcon", "Assets/Images/Instagram_Icon.png", "socialIcon", "Instagram", "https://www.instagram.com/cin7online/", [], "_blank");
        let LinkedInIcon = new Imagebox("socialIcon", "Assets/Images/LinkedIn_Icon.png", "socialIcon", "LinkedIn", "https://www.linkedin.com/company/cin7/", [], "_blank")

        SocialMediaDiv.appendChild(FacebookIcon);
        SocialMediaDiv.appendChild(TwitterIcon);
        SocialMediaDiv.appendChild(InstagramIcon);
        SocialMediaDiv.appendChild(LinkedInIcon);

        FooterSection.appendChild(SocialMediaDiv);
        
        document.getElementById(Container).appendChild(FooterSection);
    }
}

/***************************************************************
 *                    Event Management Table                   *
 ***************************************************************/
class EventManagementTable {
    constructor() {
    }

    Render(Container) {
        let EventTableSection = new Div("TableSection");
        EventTableSection.id = "TableSection";

        let EventTable = new Table("Table", "Table");
        EventTable.id = "Table";

        const headers = [
            "Event Name",
            "Category",
            "StartDateTime",
            "EndDateTime",
            "Venue",
            "Vendors",
            "",
            ""
        ];

        let HeaderRow = new TableRow(null, "header-row");
        headers.forEach(headerText => {
            let HeaderCell = new TableHeader(headerText, null, "header-cell");
            HeaderRow.appendChild(HeaderCell);
        });

        EventTable.appendChild(HeaderRow);

        const requestHandler = new RequestHandler("http://localhost:88/Cin7.Eventz.API/", {});

        requestHandler
            .Get("event")
            .then((Response) => {
                if (Response.Success) {
                    Response.Data.forEach(data => {
                        let Row = new TableRow();

                        let EventNameCell = new TableData(data.Name, "eventName" + data.Id);
                        Row.appendChild(EventNameCell);

                        let EventCategoryCell = new TableData(data.EventTypeName, "eventCategory" + data.Id);
                        Row.appendChild(EventCategoryCell);

                        let StartDateCell = new TableData(data.StartDateTime, "startDate" + data.Id);
                        Row.appendChild(StartDateCell);

                        let EndDateCell = new TableData(data.EndDateTime, "endDate" + data.Id);
                        Row.appendChild(EndDateCell);

                        let VenueCell = new TableData(data.Venue, "venue" + data.Id);
                        Row.appendChild(VenueCell);

                        let VendorsCell = new TableData(data.VendorName, "vendors" + data.Id);
                        Row.appendChild(VendorsCell);

                        let EditCell = new TableData();
                        let EventEditIcon = new Imagebox("Edit" + data.Id, "Assets/Images/Edit_Icon.png", "Edit");
                        EditCell.appendChild(EventEditIcon);
                        Row.appendChild(EditCell);

                        EventEditIcon.onclick = () =>
                            this.ShowEventPopup(Container, true, data.Id, SaveEventDetail);

                        let DeleteCell = new TableData();
                        let DeleteIcon = new Imagebox("Delete" + data.Id, "Assets/Images/Delete_Icon.png", "Delete");
                        DeleteCell.appendChild(DeleteIcon);
                        Row.appendChild(DeleteCell);

                        DeleteCell.onclick = () => {
                            if (confirm("Are you sure to Delete?")) {
                                requestHandler
                                    .Delete(`/event/${data.Id}`)
                                    .then(() => {
                                        alert("Event deleted successfully!");
                                        Row.remove();
                                    })
                                    .catch(() => {
                                        alert("Failed to delete event.");
                                    });
                            }
                        };

                        EventTable.appendChild(Row);
                    });
                } else {
                    alert(Response.Message);
                }
            })
            .catch(() => {
                alert("Failed to fetch event details");
            });

        EventTableSection.appendChild(EventTable);

        document.getElementById(Container).appendChild(EventTableSection);

        let AddEventButtonContainer = new Div("addEventButtonContainer");
        AddEventButtonContainer.id = "addEventButtonContainer";

        let AddEventButton = new Imagebox("AddEventButton", "Assets/Images/Plus_Icon.png", "Add New Event");
        AddEventButton.className = "add-eventbutton";

        AddEventButton.onclick = () => this.ShowEventPopup(Container, false, 0, SaveEventDetail);
        AddEventButtonContainer.appendChild(AddEventButton);

        document.getElementById(Container).appendChild(AddEventButtonContainer);
    }

    ShowEventPopup(Container, IsEdit, Id, SaveEvent)
    {
        const overlay = document.createElement("div");
        overlay.classList.add("transparent-overlay");


        document.body.appendChild(overlay);

        const EventPopupInstance = new EventPopup();

        EventPopupInstance.Render(
            Container,
            SaveEvent,
            () =>
            {
                document.getElementById("DivEventPopup").remove();
                overlay.remove();
            },
            IsEdit,
            Id
        );
    }
}

/***************************************************************
 *                   Vendor Management Table                   *
 ***************************************************************/
class VendorManagementTable {
    constructor()
    {

    }

    Render(Container) {
        let VendorTableSection = new Div("TableSection");
        VendorTableSection.id = "TableSection";

        let VendorTable = new Table("Table", "Table");
        VendorTable.id = "Table";

        const headers = [
            "Vendor Name",
            "Category",
            "Email",
            "Contact Number",
            "Details",
            "",
            ""
        ];

        let HeaderRow = new TableRow(null, "header-row");
        headers.forEach(headerText => {
            let HeaderCell = new TableHeader(headerText, null, "header-cell");
            HeaderRow.appendChild(HeaderCell);
        });

        VendorTable.appendChild(HeaderRow);

        const requsestHandller = new RequestHandler("http://localhost:88/Cin7.Eventz.API/", {});

        requsestHandller.Get("vendor")
            .then((Response) => {

                if (Response.Success) {
                    Response.Data.forEach(data => {
                        let Row = new TableRow();

                        let VendorNameCell = new TableData(data.Name, "vendorName" + data.Id);
                        Row.appendChild(VendorNameCell);

                        let VendorCategoryCell = new TableData(data.VendorTypeName, "vendorCategory" + data.Id);
                        Row.appendChild(VendorCategoryCell);

                        let EmailCell = new TableData(data.Email, "email" + data.Id);
                        Row.appendChild(EmailCell);

                        let ContactCell = new TableData(data.ContactNumber, "contact" + data.Id);
                        Row.appendChild(ContactCell);

                        let DetailsCell = new TableData(data.Details, "details" + data.Id);
                        Row.appendChild(DetailsCell);

                        let EditCell = new TableData();
                        let VendorEditIcon = new Imagebox("Edit" + data.Id, "Assets/Images/Edit_Icon.png", "Edit");
                        EditCell.appendChild(VendorEditIcon);
                        Row.appendChild(EditCell);

                        VendorEditIcon.onclick = () => this.ShowVendorPopup(Container, true, data.Id, SaveVendorDetail);

                        let DeleteCell = new TableData();
                        let DeleteIcon = new Imagebox("Delete" + data.Id, "Assets/Images/Delete_Icon.png", "Delete");
                        DeleteCell.appendChild(DeleteIcon);
                        Row.appendChild(DeleteCell);
                        DeleteCell.onclick = () => {
                            if (confirm("Are you sure?")) {
                                requsestHandller
                                    .Delete(`/vendor/${data.Id}`)
                                    .then(() => console.log("Done"))
                                    .catch(() => console.log("Error"));
                            }
                        };


                        VendorTable.appendChild(Row);
                    })
                } else {
                    alert(Response.Message);
                }
            })
            .catch((Error) => {
                alert("Failed to get vendor details.");
                console.error("Error:", Error);
            })

        VendorTableSection.appendChild(VendorTable);

        document.getElementById(Container).appendChild(VendorTableSection);

        let AddVendorButtonContainer = new Div("addVendorButtonContainer");
        AddVendorButtonContainer.id = "addVendorButtonContainer";

        let AddVendorButton = new Imagebox("AddVendorButton", "Assets/Images/Plus_Icon.png", "Add New Vendor");
        AddVendorButton.className = "add-vendorbutton";

        AddVendorButton.onclick = () => this.ShowVendorPopup(Container, false, 0, SaveVendorDetail);
        AddVendorButtonContainer.appendChild(AddVendorButton);

        document.getElementById(Container).appendChild(AddVendorButtonContainer);
    }
    ShowVendorPopup(Container, IsEdit, Id, SaveVendorDetail)
    {
        const overlay = document.createElement("div");
        overlay.classList.add("transparent-overlay");


        document.body.appendChild(overlay);

        const VendorPopupInstance = new VendorPopup();

        VendorPopupInstance.Render(
            Container,
            SaveVendorDetail,
            () =>
            {
                document.getElementById("DivVendorPopup").remove();
                overlay.remove();
            },
            IsEdit,
            Id
        );

    }
}