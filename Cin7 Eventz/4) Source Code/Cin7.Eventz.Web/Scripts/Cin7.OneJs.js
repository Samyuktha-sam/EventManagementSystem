/****************************************************************
 *                  Cin7.OneJs                                  *
 *                  (c) 2024 Cin7                               *
 *                                                              *
 * Description  :   Cin7.OneJs is a JavaScript library that     *
 *                  provides a set of DOM manipulation and      *
 *                  utility functions to simplify the           *
 *                  development of web applications.            *
 * Version      :   v1.0.0.0                                    *
 * Created      :   2024-10-30                                  *
 * Contributors :   pathum.premaratne@cin7.com                  *
 *                                                              *
 ****************************************************************/

/****************************************************************
 *                      Utility Classes                         *
 ****************************************************************/
class Integers
{
    constructor()
    {
        this.Zero = 0;
        this.One = 1;
        this.Two = 2;
        this.Three = 3;
        this.Four = 4;
        this.Five = 5;
        this.Six = 6;
        this.Seven = 7;
        this.Eight = 8;
        this.Nine = 9;
        this.Ten = 10;
        this.Fifteen = 15;
        this.Sixteen = 16;
        this.Twenty = 20;
        this.TwentyFour = 24;
        this.Thirty = 30;
        this.ThirtyTwo = 32;
    }
}
class Strings
{
    constructor()
    {
        this.Empty = "";
        this.Space = " ";
        this.Comma = ",";
        this.Colon = ":";
        this.SemiColon = ";";
        this.Dot = ".";
        this.Dash = "-";
        this.Underscore = "_";
        this.Slash = "/";
        this.BackSlash = "\\";
        this.NewLine = "\n";
        this.Tab = "\t";
        this.DoubleQuote = "\"";
        this.SingleQuote = "'";
    }
}


/****************************************************************
 *                      Global Variables                        *
 ****************************************************************/
const Int = new Integers();
const Str = new Strings(); 


/****************************************************************
 *                      Extentions                              *
 ****************************************************************/
String.prototype.Empty = Str.Empty;

/**
 * Check whether the string is null or empty.
 * @returns {boolean} True if the string is null or empty.
 */
String.prototype.IsNullOrEmpty = () => this === Str.Empty;


/****************************************************************
 *                      Supprotive  Classes                     *
 ****************************************************************/
class Attribute
{
    /**
     * Attribute class to be used for HTML Elements.
     * @param {string} Name Name of the attribute.
     * @param {object} Value Value of the attribute.
     */
    constructor(Name, Value)
    {
        this.Name = Name;
        this.Value = Value;
    }
}

class BaseElement
{
    /**
     * Abstract class that creates a new HTML element with the given tag and attributes.
     * @param {string} Tag HTML tag name for the element.
     * @param {Attribute[]} Attributes Array of attributes for the element.
     */
    constructor(Tag, Attributes)
    {
        if (this.constructor === BaseElement)
            throw new Error("Cannot create an instance of an abstract class.");

        let Element = document.createElement(Tag);

        for (let Counter = Int.Zero, Length = Attributes.length; Counter < Length;Counter++)
            Element.setAttribute(Attributes[Counter].Name, Attributes[Counter].Value);

        return Element;
    }
}

/****************************************************************
 *                      Element  Classes                        *
 ****************************************************************/
class Span extends BaseElement
{
     /**
      * Creates a new Label element.
      * @param {string} Id - The ID of the span element.
      * @param {string} CssClass - The CSS class of the span element.
      * @param {Array} Attributes - Additional attributes for the span element.
      */
     constructor(Id, CssClass, Attributes = [])
    {
        if (Id !== null && Id !== String.Empty)
            Attributes.push(new Attribute("id", Id));

        if (CssClass !== null && CssClass !== String.Empty)
            Attributes.push(new Attribute("class", CssClass));

        return super("span", Attributes);
    }
}

class Label extends BaseElement
{
    /**
     * Creates a new Label element.
     * @param {string} Id - The ID of the label element.
     * @param {string} CssClass - The CSS class of the label element.
     * @param {Array} Attributes - Additional attributes for the label element.
     */
    constructor(Id, CssClass, Attributes = [])
    {
        if (Id !== null && Id !== String.Empty)
            Attributes.push(new Attribute("id", Id));

        if (CssClass !== null && CssClass !== String.Empty)
            Attributes.push(new Attribute("class", CssClass));

        return super("label", Attributes);
    }
}

 class Div extends BaseElement
 {
     /**
     * Creates a new Div element.
     * @param {string} Id - The ID of the div element.
     * @param {string} CssClass - The CSS class of the div element.
     * @param {Array} Attributes - Additional attributes for the div element.
     */
    constructor(Id, CssClass, Attributes = [])
    {
        if (Id !== null && Id != String.Empty)
            Attributes.push(new Attribute("id", Id));

        if (CssClass !== null && CssClass !== String.Empty)
            Attributes.push(new Attribute("class", CssClass));

        return super("div", Attributes);
    }
}

 class Hr extends BaseElement
 {
     /**
     * Creates a new Hr element.
     * @param {string} Id - The ID of the hr element.
     * @param {string} CssClass - The CSS class of the hr element.
     * @param {Array} Attributes - Additional attributes for the hr element.
     */
    constructor(Id, CssClass, Attributes = [])
    {
        if (Id !== null && Id !== String.Empty)
            Attributes.push(new Attribute("id", Id));

        if (CssClass !== null && CssClass !== String.Empty)
            Attributes.push(new Attribute("class", CssClass));
       
        return super("hr",Attributes)
    }
}

 class SelectItem extends BaseElement
{
    /**
     * Creates a new SelectItem ("option") element.
     * @param {string} Value - The value attribute of the option element.
     * @param {string} Text - The text content of the option element.
     * @param {Array} Attributes - Additional attributes for the option element.
     */
    constructor(Value, Text, Attributes = [])
    {
        if (Value !== null && Value !== String.Empty)
            Attributes.push(new Attribute("value", Value));
        
        if (Text !== null && Text !== String.Empty)
            Attributes.push(new Attribute("text", Text));
       
        let option = super("option", Attributes);
        option.textContent = Text;

        return option;
    }
}

class Select extends BaseElement {
    /**
     * Creates a new Select (`select`) element with options.
     * @param {string} Id - The ID of the select element.
     * @param {string} CssClass - The CSS class for the select element.
     * @param {Array} Options - Array of options (objects of SelectItem).
     * @param {Array} Attributes - Additional attributes for the select element.
     */
    constructor(Id, CssClass, Options = [], Attributes = [], DefaultText = "Please select one") {
        if (Id !== null && Id !== String.Empty)
            Attributes.push(new Attribute("id", Id));

        if (CssClass !== null && CssClass !== String.Empty)
            Attributes.push(new Attribute("class", CssClass));

        const SelectElement = super("select", Attributes);
        this.SelectElement = SelectElement;
  
        const defaultOption = new SelectItem("", DefaultText);
        SelectElement.add(defaultOption);

        Options.forEach((Option) => {
            SelectElement.add(Option);
        });

        this.AddOption = (Option) => {
            SelectElement.add(Option);
        }

        this.SetValue = (Value) => {
            const OptionsList = Array.from(this.SelectElement.options);
            const NewOptionToSelect = OptionsList.find((Option) => {
                return String(Option.value) === String(Value);
            });
            if (NewOptionToSelect) {
                OptionsList.forEach((option) => option.removeAttribute("selected"));
                NewOptionToSelect.setAttribute("selected", "selected");
                this.SelectElement.value = Value;
            } else {
                console.error(`Option with value "${Value}" not found.`);
            }
        };

        this.SetText = (Text) => {
            const OptionsList = Array.from(this.SelectElement.options);
            const NewOptionToSelect = OptionsList.find((Option) => Option.text === Text);

            if (NewOptionToSelect) {
                OptionsList.forEach((option) => option.removeAttribute("selected"));
                NewOptionToSelect.setAttribute("selected", "selected");
                this.SelectElement.value = NewOptionToSelect.value;
            } else {
                console.error(`Option with text "${Text}" not found.`);
            }
        };

        this.SetIndex = (Index) => {
            const OptionsList = Array.from(this.SelectElement.options);

            if (Index >= 0 && Index < OptionsList.length) {
                OptionsList.forEach((option) => option.removeAttribute("selected"));
                OptionsList[Index].setAttribute("selected", "selected");
                this.SelectElement.selectedIndex = Index;
            } else {
                console.error("Invalid index");
            }
        };

        this.GetText = () => {
            const selectedIndex = this.GetIndex();
            return this.SelectElement.options[selectedIndex]?.text || "";
        };

        this.GetValue = () => {
            return this.SelectElement.value;
        };

        this.GetIndex = () => {
            return this.SelectElement.selectedIndex;
        };

        return SelectElement;
    }
}

class Newline extends BaseElement
{
    /**
     * Creates a new Newline ("br") element.
     * @param {Array} Attributes - Additional attributes for the newline element.
     */
    constructor(Attributes = [])
    {
        return super("br", Attributes); 
    }
}

class JavaScript extends BaseElement
{
    /**
     * Creates a new JavaScript ("script") element.
     * @param {string} Src - The source URL for the script.
     * @param {Array} Attributes - Additional attributes for the script element.
     */
    constructor(Src, Attributes = [])
    {
        if (Src !== null && Src != String.Empty)
            Attributes.push(new Attribute("src", Src)); 

        Attributes.push(new Attribute("type", "text/javascript")); 

        return super("script", Attributes); 
    }
}

class StyleSheet extends BaseElement
{
    /**
     * Creates a new StyleSheet ("link").
     * @param {string} Href - The URL of the stylesheet.
     * @param {Array} Attributes - Additional attributes for the link element.
     */
    constructor(Href, Attributes = [])
    {
        if (Href !== null && Href !== String.Empty)
            Attributes.push(new Attribute("Href", Href));

        Attributes.push(new Attribute("Rel", "stylesheet"));

        return super("link", Attributes); 
    }
}

class TextArea extends BaseElement
{
    /**
     * Creates a new TextArea ("textarea").
     * @param {string} Id - The ID of the textarea element.
     * @param {string} CssClass - The CSS class of the textarea element.
     * @param {Array} Attributes - Additional attributes for the textarea element.
     */
    constructor(Id, CssClass, Attributes = [])
    {
        if (Id !== null && Id !== String.Empty)
            Attributes.push(new Attribute("id", Id));

        if (CssClass !== null && CssClass != String.Empty)
            Attributes.push(new Attribute("class", CssClass));

        const textArea = super("textarea", Attributes);

        textArea.GetValue = () => {
            return this.value;
        }

        textArea.SetValue = (val) => {
            this.value = val;
        }

        return textArea;
    }
}

class Audio extends BaseElement
{
    /**
     * Creates a new Audio ("audio").
     * @param {string} Id - The ID of the audio element.
     * @param {string} Source - The source URL for the audio.
     * @param {string} AutoPlay - Whether the audio should autoplay.
     * @param {string} Controls - Whether the audio should have controls.
     * @param {string} Muted - Whether the audio should be muted.
     * @param {string} Loop - Whether the audio should loop.
     * @param {string} Preload - Preload value for the audio.
     * @param {Array} Attributes - Additional attributes for the audio element.
     */
    constructor(Id, Source, AutoPlay, Controls, Muted, Loop, Preload, Attributes = [])
    {
        if (Id !== null && Id !== String.Empty)
            Attributes.push(new Attribute("id", Id));

        if (Source !== null && Source !== String.Empty)
            Attributes.push(new Attribute("src", Source));

        if (AutoPlay === "true")
            Attributes.push(new Attribute("autoplay", "autoplay"));

        if (Controls === "true")
            Attributes.push(new Attribute("controls", "controls"));

        if (Muted === "true")
            Attributes.push(new Attribute("muted", "muted"));

        if (Loop === "true")
            Attributes.push(new Attribute("loop", "loop"));

        if (Preload !== null && Preload !== String.Empty)
            Attributes.push(new Attribute("preload", Preload));

        return super("audio", Attributes); 
    }
}

class Video extends BaseElement
{
    /**
     * Creates a new Video ("video").
     * @param {string} Id - The ID of the video element.
     * @param {string} Source - The source URL for the video.
     * @param {string} Poster - The poster image URL for the video.
     * @param {string} AutoPlay - Whether the video should autoplay.
     * @param {string} Controls - Whether the video should have controls.
     * @param {string} Muted - Whether the video should be muted.
     * @param {string} Loop - Whether the video should loop.
     * @param {string} Preload - Preload value for the video.
     * @param {Array} Attributes - Additional attributes for the video element.
     */
    constructor(Id, Source, Poster, AutoPlay, Controls, Muted, Loop, Preload, Attributes = [])
    {
        if (Id !== null && Id != String.Empty)
            Attributes.push(new Attribute("id", Id));

        if (Source !== null && Source !== String.Empty)
            Attributes.push(new Attribute("src", Source));

        if (Poster !== null && Poster !== String.Empty)
            Attributes.push(new Attribute("poster", Poster));

        if (AutoPlay === "true")
            Attributes.push(new Attribute("autoplay", "autoplay"));

        if (Controls === "true")
            Attributes.push(new Attribute("controls", "controls"));

        if (Muted === "true")
            Attributes.push(new Attribute("muted", "muted"));

        if (Loop === "true")
            Attributes.push(new Attribute("loop", "loop"));

        if (Preload !== null && Preload !== String.Empty)
            Attributes.push(new Attribute("preload", Preload));

        return super("video", Attributes); 
    }
}

class IFrame extends BaseElement
{
    /**
    * Creates a new IFrame ("iframe").
    * @param {string} Id - The ID of the iframe element.
    * @param {string} URL - The source URL for the iframe.
    * @param {string} Visible - Visibility setting for the iframe.
    * @param {string} ClassName - The CSS class of the iframe element.
    * @param {Array} Attributes - Additional attributes for the iframe element.
    */
    constructor(Id, URL, Visible, ClassName, Attributes = [])
    {
        if (Id != null && Id != String.Empty)
            Attributes.push(new Attribute("id", Id));

        if (URL != null && URL != String.Empty)
            Attributes.push(new Attribute("src", URL));

        if (Visible != null && Visible != String.Empty)
            Attributes.push(new Attribute("style", `visibility: ${Visible}`));

        if (ClassName != null && ClassName != String.Empty)
            Attributes.push(new Attribute("class", ClassName));

        return super("iframe", Attributes);
    }
}

class Table extends BaseElement
{
    /**
     * Creates a new Table ("table").
     * @param {string} Id - The ID of the table element.
     * @param {string} ClassName - The CSS class of the table element.
     * @param {Array} Attributes - Additional attributes for the table element.
     */
    constructor(Id, ClassName, Attributes = [])
    {
        if (Id !== null && Id !== String.Empty)
            Attributes.push(new Attribute("id", Id)); 

        if (ClassName !== null && ClassName !== String.Empty)
            Attributes.push(new Attribute("class", ClassName));

        return super("table", Attributes);
    }
}

class TableRow extends BaseElement
{
    /**
     * Creates a new Table Row ("tr").
     * @param {string} Id - The ID of the row element.
     * @param {string} ClassName - The CSS class of the row element.
     * @param {Attribute[]} Attributes - Additional attributes for the row element.
     */
    constructor(Id, ClassName, Attributes = [])
    {
        if (Id !== null && Id !== String.Empty)
            Attributes.push(new Attribute("id", Id));

        if (ClassName !== null && ClassName !== String.Empty)
            Attributes.push(new Attribute("class", ClassName));

        super("tr", Attributes);
    }
}

class TableHeader extends BaseElement
{
    /**
     * Creates a new Table Header Cell ("th").
     * @param {string} Text - Text content for the table header cell.
     * @param {string} Id - The ID of the table header cell.
     * @param {string} ClassName - The CSS class of the table header cell.
     * @param {Attribute[]} Attributes - Additional attributes for the header cell.
     */
    constructor(Text, Id, ClassName, Attributes = [])
    {
        if (Id !== null && Id !== String.Empty)
            Attributes.push(new Attribute("id", Id));

        if (ClassName !== null && ClassName !== String.Empty)
            Attributes.push(new Attribute("class", ClassName));

        let TableHeader = super("th", Attributes);
        TableHeader.textContent = Text;

        return TableHeader;
    }
}
class TableData extends BaseElement
{
    /**
     * Creates a new Table Data Cell ("td").
     * @param {string} Text - Text content for the table data cell.
     * @param {string} Id - The ID of the table data cell.
     * @param {string} ClassName - The CSS class of the table data cell.
     * @param {Attribute[]} Attributes - Additional attributes for the data cell.
     */
    constructor(Text, Id, ClassName, Attributes = [])
    {

        if (Id !== null && Id !== String.Empty)
            Attributes.push(new Attribute("id", Id));

        if (ClassName !== null && ClassName !== String.Empty)
            Attributes.push(new Attribute("class", ClassName));

        let element = super("td", Attributes);
        element.textContent = Text;

        return element;
    }
}

class FileUpload extends BaseElement
{
    /**
    * Creates a new FileUpload ("<input type="file">") element.
    * @param {string} Id - The ID of the file input element.
    * @param {Array} Attributes - Additional attributes for the file input element.
    */
    constructor(Id, Attributes = [])
    {
        if (Id !== null && Id !== String.Empty)
            Attributes.push(new Attribute("id", Id));

        Attributes.push(new Attribute("type", "file"));

        return super("input", Attributes); 
    }
}

class Form extends BaseElement
{
    /**
     * Creates a new Form ("form") element.
     * @param {string} Id - The ID of the form element.
     * @param {Array} Attributes - Additional attributes for the form element.
     */
    constructor(Id, Attributes = [])
    {
        if (Id !== null && Id !== String.Empty)
            Attributes.push(new Attribute("id", Id));

        return super("form", Attributes); 
    }
}

class Imagebox extends BaseElement
{
    /**
     * Creates a new Imagebox ("img") element wrapped in an anchor ("a") element using the HyperLink class.
     * @param {string} Id - The ID of the image element.
     * @param {string} Source - The source URL for the image.
     * @param {string} Title - The title attribute for the image.
     * @param {string} AlternateText - The alternate text (`alt`) for the image.
     * @param {string} Link - The hyperlink URL for the image.
     * @param {Array} Attributes - Additional attributes for the image element.
     * @param {string} LinkTarget - Specifies where to open the link (_self, _blank, etc.).
     */
    constructor(Id, Source, Title, AlternateText, Link, Attributes = [], LinkTarget = "_self")
    {
        if (Id !== null && Id !== String.Empty)
            Attributes.push(new Attribute("id", Id));

        if (Source !== null && Source !== String.Empty)
            Attributes.push(new Attribute("src", Source));

        if (Title !== null && Title !== String.Empty)
            Attributes.push(new Attribute("title", Title));

        if (AlternateText !== null && AlternateText !== String.Empty)
            Attributes.push(new Attribute("alt", AlternateText));
        
        const ImageBox = super("img", Attributes);

        if (Link !== null && Link !== String.Empty)
        {
            return new HyperLink(Link, null, null, null, [
                new Attribute("target", LinkTarget)
            ], ImageBox);
        }
        return ImageBox;
    }
}


class List extends BaseElement
{
    /**
     * Creates a new `<ul>` element.
     * @param {string} Id - The ID of the unordered list element (optional).
     * @param {string} CssClass - The CSS class of the unordered list element (optional).
     */
    constructor(Id, CssClass, Attributes = [])
    {
        if (Id !== null && Id !== String.Empty)
            Attributes.push(new Attribute("id", Id));

        if (CssClass !== null & CssClass != String.Empty)
            Attributes.push(new Attribute("class", CssClass));

        return super("ul", Attributes);
    }
}

class OrderedList extends BaseElement
{
    /**
     * OrderedList class to create an ordered list (ol) HTML element.
     * @param {string} Id The ID of the ordered list element.
     * @param {string} CssClass The CSS class for the ordered list element.
     * @param {Array} Attributes Additional attributes to be added to the ordered list element.
     */
    constructor(Id, CssClass, Attributes = [])
    {
        if (Id !== null && Id !== String.Empty)
            Attributes.push(new Attribute("id", Id));

        if (CssClass !== null && CssClass !== String.Empty)
            Attributes.push(new Attribute("class", CssClass));

        return super("ol", Attributes);
    }
}

class ListItem extends BaseElement
{
    /**
     * Creates a new `<li>` element.
     * @param {string} Id - The ID of the list item element (optional).
     * @param {string} CssClass - The CSS class of the list item element (optional).
     */
    constructor(Id, CssClass, Attributes = [])
    {
        if (Id !== null && Id !== String.Empty)
            Attributes.push({ Name: "id", Value: Id });

        if (CssClass !== null && CssClass !== String.Empty)
            Attributes.push({ Name: "class", Value: CssClass });

        return super("li", Attributes);
    }
}

class HyperLink extends BaseElement
{
    /**
     * HyperLink class to create an anchor (a) HTML element.
     * @param {string} Href - The URL that the hyperlink will point to.
     * @param {string|null} Text - The text content for the hyperlink.
     * @param {string|null} Id - The ID of the hyperlink element.
     * @param {string|null} CssClass - The CSS class for the hyperlink element.
     * @param {Array} Attributes - Additional attributes for the hyperlink element.
     * @param {BaseElement|null} Child - A child element (e.g., an image) to be nested inside the hyperlink.
     */
    constructor(Href, Text = null, Id = null, CssClass = null, Attributes = [], Child = null)
    {
        const AnchorAttributes = [{ Name: "href", Value: Href }];

        if (Id !== null && Id !== String.Empty)
            AnchorAttributes.push({ Name: "id", Value: Id });

        if (CssClass !== null && CssClass !== String.Empty)
            AnchorAttributes.push({ Name: "class", Value: CssClass });
       
        Attributes.forEach(attr =>
        {
            AnchorAttributes.push(attr);
        });

        const AnchorElement = super("a", AnchorAttributes);

        if (Text !== null && Text !== String.Empty)
            AnchorElement.textContent = Text;
        
        if (Child)
            AnchorElement.appendChild(Child);

        return AnchorElement;
    }
}

class Navigation extends BaseElement
{
    /**
     * Creates a new `<nav>` element.
     * @param {string} Id - The ID of the navigation element (optional).
     * @param {Array} Attributes - Additional attributes for the navigation element.
     */
    constructor(Id, Attributes = [])
    {
        if (Id !== null && Id !== String.Empty)
            Attributes.push({ Name: "id", Value: Id });
        return super("nav", Attributes);
    }
}

class Paragraph extends BaseElement
{
    /**
     * Paragraph class to create a paragraph (p) HTML element.
     * @param {string} Text The text content of the paragraph.
     * @param {Array} Attributes Optional array of additional attributes to be added to the paragraph element.
     */
    constructor(Text, Attributes = [])
    {
        return super("p", Attributes, Text || String.Empty);
    }
}

class Heading1 extends BaseElement {
  /**
   * Heading1 class to create an <h1> HTML element.
   * @param {string} Text The text content of the heading.
   * @param {Array} Attributes Optional array of additional attributes to be added to the <h1> element.
   */
  constructor(Text, Attributes = []) {
    const Heading1 = super("h1", Attributes);

    if (Text !== null && Text !== "")
      Heading1.appendChild(document.createTextNode(Text));

    return Heading1;
  }
}

class Heading2 extends BaseElement {
  /**
   * Heading2 class to create an <h2> HTML element.
   * @param {string} Text The text content of the heading.
   * @param {Array} Attributes Optional array of additional attributes to be added to the <h2> element.
   */
  constructor(Text, Attributes = []) {
    const Heading2 = super("h2", Attributes);

    if (Text !== null && Text !== "")
      Heading2.appendChild(document.createTextNode(Text));

    return Heading2;
  }
}

class Heading3 extends BaseElement {
  /**
   * Heading3 class to create an <h3> HTML element.
   * @param {string} Text The text content of the heading.
   * @param {Array} Attributes Optional array of additional attributes to be added to the <h3> element.
   */
  constructor(Text, Attributes = []) {
    const Heading3 = super("h3", Attributes);

    if (Text !== null && Text !== "")
      Heading3.appendChild(document.createTextNode(Text));

    return Heading3;
  }
}

class Heading4 extends BaseElement {
  /**
   * Heading4 class to create an <h4> HTML element.
   * @param {string} Text The text content of the heading.
   * @param {Array} Attributes Optional array of additional attributes to be added to the <h4> element.
   */
  constructor(Text, Attributes = []) {
    const Heading4 = super("h4", Attributes);

    if (Text !== null && Text !== "")
      Heading4.appendChild(document.createTextNode(Text));

    return Heading4;
  }
}

class Heading5 extends BaseElement {
  /**
   * Heading5 class to create an <h5> HTML element.
   * @param {string} Text The text content of the heading.
   * @param {Array} Attributes Optional array of additional attributes to be added to the <h5> element.
   */
  constructor(Text, Attributes = []) {
    const Heading5 = super("h5", Attributes);

    if (Text !== null && Text !== "")
      Heading5.appendChild(document.createTextNode(Text));

    return Heading5;
  }
}

class Heading6 extends BaseElement {
  /**
   * Heading6 class to create an <h6> HTML element.
   * @param {string} Text The text content of the heading.
   * @param {Array} Attributes Optional array of additional attributes to be added to the <h6> element.
   */
  constructor(Text, Attributes = []) {
    const Heading6 = super("h6", Attributes);

    if (Text !== null && Text !== "")
      Heading6.appendChild(document.createTextNode(Text));

    return Heading6;
  }
}

class Canvas extends BaseElement
{
    /**
     * Creates a new Canvas element.
     * @param {string} Id - The ID of the canvas element
     * @param {string} CssClass - The CSS class to apply to the canvas element
     * @param {Attribute[]} Attributes - An array of additional attributes for the canvas element. (optional, default is an empty array)
     */
    constructor(Id, CssClass, Attributes = [])
    {
        if (Id !== null && Id !== String.Empty)
            Attributes.push(new Attribute("id", Id));

        if (CssClass !== null && CssClass != String.Empty)
            Attributes.push(new Attribute("class", CssClass));

        return super("canvas", Attributes);
    }
}

class Section extends BaseElement
{
    /**
     * Creates a Section element.
     * @param {string} Id - The ID of the section element. (optional)
     * @param {string} CssClass - The CSS class of the section element. (optional)
     * @param {Attribute[]} Attributes - Additional attributes for the section. (optional, default is an empty array)
     */
    constructor(Id, CssClass, Attributes = [])
    {
        if (Id !== null && Id !== String.Empty)
            Attributes.push(new Attribute("id", Id));

        if (CssClass !== null && CssClass != String.Empty)
            Attributes.push(new Attribute("class", CssClass));

        return super("section", Attributes);
    }
}

class TextBox extends BaseElement {
    /**
     * @param {string} Id - The ID of the textbox
     * @param {string} CssClass - The CSS class of the textbox
     * @param {Attribute[]} Attributes - Array of attributes for the textbox. (optional, default is an empty array)
     * @param {BaseValidationRule[]} RequiredValidations - Array of validation instances to be applied to the textbox
     */

    constructor(Id, CssClass, Attributes = [], RequiredValidations = []) {
        const Container = new Div(null, CssClass);
        if (Id !== null && Id !== String.Empty)
            Attributes.push(new Attribute("id", Id));

        if (CssClass !== null && CssClass !== String.Empty)
            Attributes.push(new Attribute("class", CssClass));

        const BaseElement = super("input", Attributes);
        this.TxtInput = BaseElement;

        const ValidatorInstance = new Validator(RequiredValidations);

        Container.IsValid = () => {
            if (RequiredValidations && RequiredValidations.length > 0) {
                ValidatorInstance.Validate(this.TxtInput.value);
                ErrorLabel.innerText = ValidatorInstance.Errors;
                this.TxtInput.setCustomValidity(
                    ValidatorInstance.Errors ? ValidatorInstance.Errors : ""
                );
            }
            return this.TxtInput.validity.valid;
        };

        Container.GetValue = () => {
            return this.TxtInput.value;
        };

        Container.SetValue = (val) => {
            this.TxtInput.value = val;
        };

        const ErrorLabel = new Label("Label-Error", CssClass);
        ErrorLabel.id = "Label-Error";

        if (RequiredValidations && RequiredValidations.length > 0) {
            this.TxtInput.oninput = (e) => {
                ValidatorInstance.Validate(e.target.value);
                ErrorLabel.innerText = ValidatorInstance.Errors;
                this.TxtInput.setCustomValidity(
                    ValidatorInstance.Errors ? ValidatorInstance.Errors : ""
                );
            };
        }

        Container.appendChild(BaseElement);
        Container.appendChild(ErrorLabel);

        return Container;
    }
}

class Button extends BaseElement
{
    /**
     * Creates a Button element.
     * @param {string} Id - The ID of the button. (optional)
     * @param {string} Text - The text displayed on the button. (optional)
     * @param {string} CssClass - The CSS class of the button. (optional)
     * @param {Attribute[]} Attributes - Additional attributes for the button. (optional, default is an empty array)
     */
    constructor(Id, Text, CssClass, Attributes = [])
    {
        if (Id !== null && Id !== String.Empty)
            Attributes.push(new Attribute("id", Id));

        if (CssClass !== null && CssClass !== String.Empty)
            Attributes.push(new Attribute("class", CssClass));

        const Button = super("button", Attributes);

        if (Text !== null && Text != String.Empty)
            Button.innerText = Text;

        return Button;
    }
}

class CommandButton extends BaseElement
{
    /**
     * Creates a Button element with an icon.
     * @param {string} Text - The text displayed on the button.
     * @param {string} Icon - The CSS class for the icon.
     * @param {string} CssClass - The CSS class of the button.
     * @param {Attribute[]} Attributes - Additional attributes for the button. 
     */
    constructor(Id, Text, Icon, CssClass, Attributes = [])
    {
        if (Id !== null && Id !== String.Empty)
            Attributes.push(new Attribute("id", Id));
        

        if (CssClass !== null && CssClass !== String.Empty)
            Attributes.push(new Attribute("class", CssClass));
        
        const button = super("button", Attributes);
        
        if (Icon !== null && Icon !== "")
        {
            const iconElement = document.createElement("i");
            iconElement.className = Icon;
            button.appendChild(iconElement);
        }
        
        if (Text !== null && Text !== String.Empty)
            button.appendChild(document.createTextNode(Text));

        return button;
    }
}

class Reset extends BaseElement
{
    /**
     * Creates a Button element.
     * @param {string} Id - The ID of the button. 
     * @param {string} Text - The text displayed on the button.
     * @param {string} CssClass - The CSS class of the button.
     * @param {Attribute[]} Attributes - Additional attributes for the button. (optional, default is an empty array)
     */
    constructor(Id, Text, CssClass, Attributes = [])
    {
        if (Id !== null && Id !== String.Empty)
            Attributes.push(new Attribute("id", Id));

        if (CssClass !== null && CssClass !== String.Empty)
            Attributes.push(new Attribute("class", CssClass));

        if (Text !== null && Text != String.Empty)
            Attributes.push(new Attribute("text", Text));

        Attributes.push(new Attribute("type", "reset"));

        return super("input", Attributes);
    }
}

class Submit extends BaseElement
{
    /**
     * Creates a Submit element.
     * @param {string} Id - The ID of the button. (optional)
     * @param {string} Text - The text displayed on the button. (optional)
     * @param {string} CssClass - The CSS class of the button. (optional)
     * @param {Attribute[]} Attributes - Additional attributes for the button. (optional, default is an empty array)
     */
    constructor(Id, Text, CssClass, Attributes = [])
    {
        if (Id !== null && Id !== String.Empty)
            Attributes.push(new Attribute("id", Id));

        if (CssClass !== null && CssClass !== String.Empty)
            Attributes.push(new Attribute("class", CssClass));

        if (Text !== null && Text != String.Empty)
            Attributes.push(new Attribute("value", Text));

        Attributes.push(new Attribute("type", "submit"));

        return super("input", Attributes);
    }
}

class NumberBox extends BaseElement
{
    /**
     * Creates a NumberBox element.
     * @param {string} Id - The ID of the number input. (optional)
     * @param {string} CssClass - The CSS class of the number input. (optional)
     * @param {Attribute[]} Attributes - Additional attributes for the number input. (optional)
     */
    constructor(Id, CssClass, Attributes= [])
    {
        if (Id !== null && Id !== String.Empty)
            Attributes.push(new Attribute("id", Id));

        if (CssClass !== null && CssClass !== String.Empty)
            Attributes.push(new Attribute("class", CssClass));

        Attributes.push(new Attribute("type", "number"));
        
        return super("input", Attributes);
    }
}

class EmailBox extends BaseElement
{
    /**
     * Creates an EmailBox element.
     * @param {string} Id - The ID of the email input. (optional)
     * @param {string} CssClass - The CSS class of the email input. (optional)
     * @param {Attribute[]} Attributes - Additional attributes for the email input. (optional)
     */
    constructor(Id, CssClass, Attributes = [])
    {
        if (Id !== null && Id !== String.Empty)
            Attributes.push(new Attribute("id", Id));

        if (CssClass !== null && CssClass !== String.Empty)
            Attributes.push(new Attribute("class", CssClass));

        Attributes.push(new Attribute("type", "email"));

        return super("input", Attributes);
    }
}

class PasswordBox extends BaseElement
{
    /**
    * Creates a PasswordBox element.
    * @param {string} Id - The ID of the password input. (optional)
    * @param {string} CssClass - The CSS class of the password input. (optional)
    * @param {Attribute[]} Attributes - Additional attributes for the password input. (optional)
    */
    constructor(Id, CssClass, Attributes = [])
    {
        if (Id !== null && Id !== String.Empty)
            Attributes.push(new Attribute("id", Id));

        if (CssClass !== null && CssClass !== String.Empty)
            Attributes.push(new Attribute("class", CssClass));

        Attributes.push(new Attribute("type", "password"));

        return super("input", Attributes, String.Empty);
    }
}

class RadioButton extends BaseElement
{
    /**
     * Creates a RadioButton element.
     * @param {string} Id - The ID of the radio button. (optional)
     * @param {string} Name - The name of the radio button group. (optional)
     * @param {Attribute[]} Attributes - Additional attributes for the radio button. (optional)
     */
    constructor(Id, Name, Attributes = [])
    {
        if (Id !== null && Id !== String.Empty)
            Attributes.push(new Attribute("id", Id));

        if (Name !== null && Name !== String.Empty)
            Attributes.push(new Attribute("name", Name));

        Attributes.push(new Attribute("type", "radio"));

        return super("input", Attributes, String.Empty);
    }
}

class CheckBox extends BaseElement
{
    /**
    * Creates a CheckBox element.
    * @param {string} Id - The ID of the checkbox. 
    * @param {boolean} Checked - Whether the checkbox is checked. 
    * @param {Attribute[]} Attributes - Additional attributes for the checkbox.
    */
    constructor(Id, Checked, Attributes = [])
    {
        if (Id !== null && Id !== String.Empty)
            Attributes.push(new Attribute("id", Id));

        if (Checked === true)
            Attributes.push(new Attribute("checked", "checked"));

        Attributes.push(new Attribute("type", "checkbox"));

        return super("input", Attributes, String.Empty);
    }
}

/****************************************************************
 *                         Validations                          *
 ****************************************************************/

class BaseValidationRule
{
    constructor()
    {
        this.Errors = null;
    }

    SetError(ErrorMessage)
    {
        this.Errors = ErrorMessage;
    }

    ClearErrors()
    {
        this.Errors = null;
    }

    GetErrors()
    {
        return this.Errors;
    }
}
 
class Validator
{
    constructor(validationRules)
    {
        this.Validations = validationRules || [];
        this.Errors = null;
    }

    ClearErrors()
    {
        this.Errors = [];
    }

    SetError(ErrorMessage)
    {
        this.Errors.push(ErrorMessage);
    }

    AddValidation(Validation)
    {
        this.Validations.push(Validation);
    }

    Validate(Input)
    {
        this.ClearErrors();

        for (let Counter = Int.Zero, Length = this.Validations.length; Counter < Length; Counter++)
        {
            const Rule = this.Validations[Counter];
            const Result = Rule.ValidateInput(Input);

            if (!Result)
            {
                this.SetError(Rule.GetErrors());

                return false;
            }
        }

        return true;
    }
}

/****************************************************************
 *                      Specific Validations                    *
 ****************************************************************/

class ValidationRuleRequired extends BaseValidationRule
{
    constructor()
    {
        super();
    }

    ValidateInput(Input)
    {
        const ErrorMessage = "This field is required";

        if (!Input || Input.trim() === Str.Empty)
        {
            this.SetError(ErrorMessage);

            return false;
        }

        return true;
    }
}

class ValidationRuleType extends BaseValidationRule
{
    constructor(Types)
    {
        this.Types = Types;
        super();
    }

    ValidateInput(Input)
    {
        const ErrorMessage = [this.Types, "must be a valid type"].join(" ");

        if (typeof Input !== this.Types)
        {
            this.SetError(ErrorMessage);

            return false;
        }

        return true;
    }
}

class ValidationRuleMinLength extends BaseValidationRule
{
    constructor(MinLength)
    {
        super();
        this.MinLength = MinLength;
    }

    ValidateInput(Input)
    {
        const MinLength = this.MinLength;
        const ErrorMessage = [" must be at least ", MinLength, " characters long"].join("");

        if (Input.length < MinLength)
        {
            this.SetError(FieldName, ErrorMessage);

            return false;
        }

        return true;
    }
}

class ValidationRuleMaxLength extends BaseValidationRule
{
    constructor(MaxLength)
    {
        super();
        this.MaxLength = MaxLength;
    }

    ValidateInput(Input)
    {
        const ErrorMessage = [" must not exceed ", this.MaxLength, " characters"].join("");

        if (Input.length > this.MaxLength)
        {
            this.SetError(ErrorMessage);

            return false;
        }

        return true;
    }
}

class ValidationRuleCin7Email extends BaseValidationRule
{
    constructor()
    {
        super();
    }

    ValidateInput(Input)
    {
        const EmailRegex = /^[^\s@]+@cin7\.com$/i;
        const ErrorMessage = "must be a valid email address ending with @cin7.com";

        if (!EmailRegex.test(Input))
        {
            this.SetError(ErrorMessage);

            return false;
        }

        return true;
    }
}

class ValidationRuleEmail extends BaseValidationRule {
    constructor() {
        super();
    }

    ValidateInput(Input) {
        const GeneralEmailRegex = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;
        const ErrorMessage = "must be a valid email address.";

        if (!GeneralEmailRegex.test(Input)) {
            this.SetError(ErrorMessage);
            return false;
        }

        return true;
    }
}

class ValidationRulePassword extends BaseValidationRule
{
    constructor()
    {
        super()
    }

    ValidateInput(Input)
    {
        const PasswordRegex = /^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&])[A-Za-z\d@$!%*?&]{6,}$/;
        const ErrorMessage = "Password must be at least 6 characters long and include at least one lowercase letter, one uppercase letter, one number, and one special character";

        if (!PasswordRegex.test(Input))
        {
            this.SetError(ErrorMessage);

            return false;
        }

        return true;
    }
}

class ValidationRulePasswordMatch extends BaseValidationRule
{
    constructor(targetFieldId) {
        super(); 
        this.targetFieldId = targetFieldId; 
    }

    ValidateInput(Input)
    {
       
        const ErrorMessage = "Passwords do not match";

        const TargetField = document.getElementById(this.targetFieldId);

        if (!TargetField) {
            this.SetError(ErrorMessage.concat(", target field ID: ", this.targetFieldId, " not found."));
            return false;
        }

        if (TargetField.value !== Input) {
            this.SetError(ErrorMessage.concat(", please ensure both fields match"));

            return false;
        }

        return true;
    }
}

class ValidationRulePhoneNumber extends BaseValidationRule
{
    constructor()
    {
        super();
    }

    ValidateInput(Input)
    {
        const PhoneNumberRegex = /^\+94\d{9}$/;
        const ErrorMessage = "must be a valid Sri Lankan phone number starting with +94";

        if (!PhoneNumberRegex.test(Input))
        {
            this.SetError(ErrorMessage);

            return false;
        }
        return true;
    }
}