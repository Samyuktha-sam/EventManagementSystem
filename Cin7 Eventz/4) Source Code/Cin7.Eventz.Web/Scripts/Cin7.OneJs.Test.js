/********************************************************
 *                  Global Variables                    *
 ********************************************************/
const DivContainer = document.getElementById("DivContainer");

/********************************************************
 *                  Utility Functions                   *
 ********************************************************/

/**
 * Function: TestElement
 * ---------------------
 * Attempts to append a given element to the DivContainer 
 * @param {HTMLElement} Element - The element to be appended.
 */
function TestElement(Element)
{
    try
    {
        DivContainer.appendChild(Element);
        console.log('Element added');
    }
    catch (Exception)
    {
        console.error('Error:', Exception);
    }
}

/******************************************************
*               Element Creation                      *
*******************************************************/

let SpnTest = new Span("TestSpan", "Highlight", []);
TestElement(SpnTest);

let DivTest = new Div("TestDiv", "Highlight", []);
TestElement(DivTest);

let HrTest = new Div("TestHr", "Highlight", []);
TestElement(HrTest);

let TestOption1 = new SelectItem("mango", "Mango");
TestOption1.textContent = "mango";
let TestOption2 = new SelectItem("banana", "Banana");
TestOption2.textContent = "banana";

let DrpTest = new Select("Fruitselector", "Highlight", [TestOption1, TestOption2]);
DrpTest.SetValue();
document.getElementById("DivContainer").appendChild(DrpTest.SelectElement);
console.log("Selected Value:", DrpTest.GetValue()); 
console.log("Selected Index:", DrpTest.GetIndex()); 

let TestNewline = new Newline([{ Name: "class", Value: "line-break" }]);
TestElement(TestNewline);

let TestScript = new JavaScript("https://unpkg.com/htmx.org@2.0.3", []);
TestElement(TestScript);

let TxtTest = new TextArea("TextArea", "form-control", []);
TestElement(TxtTest);

let TestAudio = new Audio("MyAudio", "https://www.learningcontainer.com/wp-content/uploads/2020/02/Kalimba.mp3", "true", "true", "false", "true", "auto", []);
TestElement(TestAudio);

let TestVideo = new Video("MyVideo", "https://commondatastorage.googleapis.com/gtv-videos-bucket/sample/ElephantsDream.mp4", "https://images.roadtrafficsigns.com/img/lg/K/Under-Construction-Sign-K-7181.gif", "true", "true", "false", "true", "auto", []);
TestElement(TestVideo);

let TestIFrame = new IFrame("MyIframe", "https://Cin7.com", "visible", "frame-class", []);
TestElement(TestIFrame);

//let TestTable = new Table("MyTable", "table-class", []);
//TestElement(TestTable);

let TblTest = new Table("MyTable", "table-class", [
    new Attribute("style", "border-collapse: collapse; width: 90%; margin: auto;")
]);

let TableBody = TblTest.querySelector("tbody");

let Row1 = document.createElement("tr");

let ColspanCell = document.createElement("td");
ColspanCell.style.border = "1px solid black";
ColspanCell.colSpan = 8;

let HeadingWrapper = document.createElement("div");
HeadingWrapper.style.display = "flex";
HeadingWrapper.style.justifyContent = "space-between";
HeadingWrapper.style.alignItems = "center";

let TitleSpan = document.createElement("span");
TitleSpan.textContent = "Event Management";
TitleSpan.style.fontWeight = "bold";
TitleSpan.style.marginLeft = "10px";

let AddButton = new CommandButton("AddButton", null, "fa fa-plus", "btn btn-success", [new Attribute("style", "margin-right: 10px; padding: 5px; border-radius: 3px;")]);

HeadingWrapper.appendChild(TitleSpan);
HeadingWrapper.appendChild(AddButton);

ColspanCell.appendChild(HeadingWrapper);

Row1.appendChild(ColspanCell);

TableBody.appendChild(Row1);


let FilterRow = document.createElement("tr");

let FilterColspan = document.createElement("td");
FilterColspan.style.border = "1px solid black";
FilterColspan.colSpan = 8;

let FilterWrapper = document.createElement("div");
FilterWrapper.style.display = "flex";
FilterWrapper.style.justifyContent = "space-between";
FilterWrapper.style.alignItems = "center";

let SearchBox = new Textbox("TestTextbox", "TextClass", [new Attribute("placeholder", "Search"), new Attribute("style", "border: 1px solid blue; padding: 5px;")]);

let SearchButton = new CommandButton("AddButton", null, "fa fa-search", "btn btn-success", [new Attribute("style", "margin-right: 10px; padding: 5px; border-radius: 3px;")]);

FilterWrapper.appendChild(SearchBox);
FilterWrapper.appendChild(SearchButton);

FilterColspan.appendChild(FilterWrapper);
FilterRow.appendChild(FilterColspan);
TableBody.appendChild(FilterRow);

let Row2 = document.createElement("tr");

let Headers = ["Name", "Venue", "Agenda", "Venue", "Start Date Time", "End Date Time", " "];
Headers.forEach(HeaderText => {
    let HeaderCell = document.createElement("td");
    HeaderCell.textContent = HeaderText;
    HeaderCell.style.border = "1px solid black";
    HeaderCell.style.padding = "8px";
    Row2.appendChild(HeaderCell);
});

TableBody.appendChild(Row2);

let Row3 = document.createElement("tr");

let EventData = ["Annual Meeting", "Main Hall", "Company Updates", "Main Hall", "2024-12-15 10:00 AM", "2024-12-15 02:00 PM"];

EventData.forEach(DataText => {
    let DataCell = document.createElement("td");
    DataCell.textContent = DataText;
    DataCell.style.border = "1px solid black";
    DataCell.style.padding = "8px";
    Row3.appendChild(DataCell);
});

let ActionsCell = document.createElement("td");
ActionsCell.style.border = "1px solid black";
ActionsCell.style.padding = "8px";

let EditButton = new CommandButton("EditButton", null, "fa fa-pencil-alt", "btn btn-primary", [new Attribute("style", "margin-right: 5px; padding: 5px; border-radius: 3px;")]);
let DeleteButton = new CommandButton("DeleteButton", null, "fa fa-trash", "btn btn-danger", [new Attribute("style", "padding: 5px; border-radius: 3px;")]);

ActionsCell.appendChild(EditButton);
ActionsCell.appendChild(DeleteButton);
Row3.appendChild(ActionsCell);
TableBody.appendChild(Row3);

TestElement(TblTest);

let TestForm = new Form("TestForm", []);
TestElement(TestForm);

let TestFileUpload = new FileUpload("TestFileUpload", []);
TestElement(TestFileUpload);

let TestImagebox = new Imagebox("TestImagebox", "https://picsum.photos/seed/picsum/200/300", "Sample Image", "This is a placeholder image", [new Attribute("style", "border: 1px solid black; padding: 5px;")]);
TestElement(TestImagebox);

let TestCanvas = new Canvas("MyCanvas", "Highlight", [new Attribute("width", "200"), new Attribute("height", "100"), new Attribute("style", "border: 1px solid black")]);
TestElement(TestCanvas);

let TestSection = new Section("TestSection", "Highlight", [new Attribute("style", "border: 2px solid blue; padding: 10px;")]);
TestElement(TestSection);

let TxtBox = new Textbox("TestTextbox", "TextClass", [new Attribute("placeholder", "Enter text here"), new Attribute("style", "border: 1px solid green; padding: 10px;")]);
TestElement(TxtBox);

let CmdButton = new Button("TestButton", "Click", "btn-primary", [new Attribute("style", "margin: 5px; padding: 10px;")]);
TestElement(CmdButton);

CmdButton.onclick = (Sender) =>
{
    alert("Button Clicked!");
};

let TestHeading1 = new Heading1("This is Heading 1", [new Attribute("style", "color: red;")]);
TestElement(TestHeading1);

let TestHeading2 = new Heading2("This is Heading 2", [new Attribute("style", "color: blue;")]);
TestElement(TestHeading2);

let TestHeading3 = new Heading3("This is Heading 3", [new Attribute("style", "color: green;")]);
TestElement(TestHeading3);

let TestHeading4 = new Heading4("This is Heading 4", [new Attribute("style", "color: purple;")]);
TestElement(TestHeading4);

let TestHeading5 = new Heading5("This is Heading 5", [new Attribute("style", "color: orange;")]);
TestElement(TestHeading5);

let TestHeading6 = new Heading6("This is Heading 6", [new Attribute("style", "color: brown;")]);
TestElement(TestHeading6);

let TestList = new List("MyList", "list-class", [new Attribute("style", "background-color: lightgrey; padding: 10px; border: 1px solid black;")]);

let ListItem1 = document.createElement("li");
ListItem1.textContent = "Item 1";
TestList.appendChild(ListItem1);

let ListItem2 = document.createElement("li");
ListItem2.textContent = "Item 2";
TestList.appendChild(ListItem2);

let ListItem3 = document.createElement("li");
ListItem3.textContent = "Item 3";
TestList.appendChild(ListItem3);

TestElement(TestList);

let TestOrderedList = new OrderedList("MyOrderedList", "ordered-list-class", [new Attribute("style", "background-color: lightblue; padding: 10px; border: 1px solid black;")]);

let OrderedListItem1 = document.createElement("li");
OrderedListItem1.textContent = "Ordered Item 1"; 
TestOrderedList.appendChild(OrderedListItem1);

let OrderedListItem2 = document.createElement("li");
OrderedListItem2.textContent = "Ordered Item 2";
TestOrderedList.appendChild(OrderedListItem2);

let OrderedListItem3 = document.createElement("li");
OrderedListItem3.textContent = "Ordered Item 3";
TestOrderedList.appendChild(OrderedListItem3);

TestElement(TestOrderedList);

let TestListItem = new List("MyList", "list-class", [new Attribute("style", "background-color: lightgrey; padding: 10px; border: 1px solid black;")]);

let TestListItem1 = new ListItem("Item1", "item-class", [new Attribute("style", "color: red;")], "Item 1 Content");
TestList.appendChild(TestListItem1);

let TestListItem2 = new ListItem("Item2", "item-class", [new Attribute("style", "color: red;")], "Item 2 Content");
TestList.appendChild(TestListItem2);

let TestListItem3 = new ListItem("Item3", "item-class", [new Attribute("style", "color: red;")], "Item 3 Content");
TestListItem.appendChild(TestListItem3);

TestElement(TestListItem);

let Link = new HyperLink("GoogleLink", "https://www.google.com", "Visit Google", "hyperlink-class", [new Attribute("target", "_blank"), new Attribute("title", "Google Search")]);
TestElement(Link);

let Navigation = new Nav("Navigation", "nav-class", [new Attribute("role", "navigation"), new Attribute("style", "background-color: lightblue; padding: 15px;")]);
TestElement(Navigation);
    
let Header1 = new Header("Header", "header-class", [new Attribute("style", "background-color: #f4f4f4; padding: 20px; text-align: center;")]);

let HeaderTitle = document.createElement("h1");
HeaderTitle.textContent = "Welcome to My Website";
HeaderTitle.setAttribute("style", "margin: 0; color: #333;");

let HeaderSubtitle = document.createElement("p");
HeaderSubtitle.textContent = "Your go to destination for quality content.";
HeaderSubtitle.setAttribute("style", "margin: 5px 0 0; color: #666;");

Header1.appendChild(HeaderTitle);
Header1.appendChild(HeaderSubtitle);

TestElement(Header1);

let Paragraph1 = new Paragraph("This is a test paragraph.", [new Attribute("style", "color: #333; font-size: 16px; line-height: 1.5;")]);
TestElement(Paragraph1)

let CmdTextButton = new CommandButton("TextOnlyButton", "Submit", null, "btn btn-primary", [new Attribute("style", "margin: 5px; padding: 10px;")]);
TestElement(CmdTextButton);

CmdTextButton.onclick = (Sender) =>
{
    alert("Submited!");
}

let CmdSave = new CommandButton("TestCommandButton", "Save", "fa fa-save", "btn btn-success", [new Attribute("style", "margin: 5px; padding: 10px;")]);
TestElement(CmdSave);

CmdSave.onclick = (Sender) =>
{
    alert("Saved!");
};

let CmdReset = new Reset("TestResetButton", "Reset", "btn btn-danger", [new Attribute("style", "margin: 5px; padding: 10px;")]);
TestElement(CmdReset);

CmdReset.onclick = (Sender) =>
{
    alert("Reset!");
};

let CmdSubmit = new Submit("TestSubmit", "Submit", "btn-primary", [new Attribute("style", "margin: 5px; padding: 10px;")]);
TestElement(CmdSubmit);

CmdSubmit.onclick = (Sender) =>
{
    alert("Submited!");
};

let TestNumberBox = new NumberBox("TestNumberBox", "form-control", [new Attribute("min", "1"), new Attribute("max", "10"), new Attribute("step", "1")]);
TestElement(TestNumberBox);

let TestEmailBox = new EmailBox("EmailInput", "form-control", [new Attribute("placeholder", "Enter your email")]);
TestElement(TestEmailBox);

let TestPasswordBox = new PasswordBox("PasswordInput", "form-control", [new Attribute("placeholder", "Enter your password")]);
TestElement(TestPasswordBox);

let TestRadioButton = new RadioButton("Option1", "group1", [new Attribute("checked", "")]);
TestElement(TestRadioButton);

let TestCheckBox = new CheckBox("AgreeTerms", true, [new Attribute("class", "terms-checkbox"), new Attribute("name", "terms")]);
TestElement(TestCheckBox);