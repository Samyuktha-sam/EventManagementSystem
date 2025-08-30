const Handler = new RequestHandler("http://localhost:88/Cin7.Eventz.API/", {});

const MainContainer = document.getElementById('main');
if (MainContainer)
{
    const User = sessionStorage.getItem('currentUser');
    const CurrentPage = sessionStorage.getItem('currentPage') || 'home'; 

    if (User)
        DisplayPage(CurrentPage);
    else
    {
        const LoginPage = new Login();
        LoginPage.Render("main");
    }
}

function DisplayPage(Page)
{
    const MainContainer = document.getElementById('main');
    MainContainer.innerHTML = '';

    const HeaderBar = new HeaderSection();
    HeaderBar.Render("main");

    const FooterBar = new FooterSection();
    FooterBar.Render("main");

    switch (Page)
    {
        case 'home':
            const HomePage = new UpCommingEvents();
            HomePage.Render("main");
            break;
        case 'events':
            const EventTable = new EventManagementTable();
            EventTable.Render("main");
            break;
        case 'vendors':
            const VendorTable = new VendorManagementTable();
            VendorTable.Render("main");
            break;
        case 'settings':
            const ResetPassword = new ChangePassword();
            ResetPassword.Render("main");
            break;
        default:
            console.error('Invalid page:', Page);
            break;
    }
}

function NavigateTo(Page)
{
    sessionStorage.setItem('currentPage', Page);
    DisplayPage(Page);
}

function DisplayHome() {
    const MainContainer = document.getElementById('main');
    MainContainer.innerHTML = '';

    const HomePage = new UpCommingEvents();
    HomePage.Render("main")

    const HeaderBar = new HeaderSection();
    HeaderBar.Render("main");

    const FooterBar = new FooterSection();
    FooterBar.Render("main");
}

function OnLogin(Email, Password)
{
    Handler.Put("user/signin", { email: Email, password: Password })
        .then(data => {
            console.log('Success:', data)
            if (data.Success) {
                console.log(data.Data)
                sessionStorage.setItem('currentUser', data.Data.Id);
                DisplayHome();
            } else {
                alert(data.Message);
            }
        })
        .catch(error => console.error('Error:', error));
}

function HandleLogout()
{
    const Confirmation = window.confirm('Do you want to logout from Cin7 Eventz?');
    if (Confirmation)
    {
        sessionStorage.removeItem('currentUser')
        sessionStorage.clear();
        localStorage.clear();

        const MainContainer = document.getElementById('main');
        MainContainer.innerHTML = '';

        const LoginPage = new Login();
        LoginPage.Render("main");
    }
}

function SaveVendorDetail(Id, VendorName, VendorType, ContactNumber, Email, Details)
{
    const VendorData = {
        Id: Id,
        Name: VendorName,
        TypeId: VendorType,
        ContactNumber: ContactNumber,
        Email: Email,
        Details: Details,
        UserCreated: sessionStorage.getItem('currentUser')
    };

    Handler.Put("vendor/save", VendorData)
        .then((Data) => {
            alert("Vendor details saved successfully!");
            NavigateTo("vendors");
        })
        .catch((Error) => {
            alert("Failed to save vendor details.");
        });
}

function SaveEventDetail(Id, EventName, EventCategory, StartTime, EndTime, Venue, VendorName)
{
    const EventData = {
        Id: Id,
        TypeId: EventCategory,
        Venue: Venue,
        Name: EventName,
        VendorId: [parseInt(VendorName)],
        StartDateTime: StartTime,
        Status: "New",
        EndDateTime: EndTime,
        IsPublic: 1,
        UserCreated: sessionStorage.getItem('currentUser'),
    };

    Handler.Put("event/save", EventData)
        .then((Data) => {
            alert("Event details updated successfully!");
            NavigateTo("events");
        })
        .catch((Error) => {
            alert("Failed to update event details.");
        });
}
function OnChangePassword(Email, CurrentPassword, NewPassword)
{
    Handler.Put("user/changepassword", { email: Email, currentPassword: CurrentPassword, newPassword: NewPassword })
        .then(data =>
        {
            console.log('Success:', data);
            if (data.Success)
                alert("Password reset successful!");
            else
                alert(data.Message);
        })
        .catch(error => 
        {
            console.error('Error:', error);
            alert("An error occurred while resetting the password");
        });
}

function InitializeCarousel(Selector)
{
    const owl = document.querySelector(Selector);
    if (owl)
    {
        $(owl).owlCarousel({
            items: 3,
            margin: 10,
            autoplay: true,
            autoplayTimeout: 3000,
            autoplayHoverPause: true,
            loop: true,
            nav: true,
            dots: false
        });
    } else
    {
        console.error('Owl Carousel element not found for selector: ${ selector }');
    }
}