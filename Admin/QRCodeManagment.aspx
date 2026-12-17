<%@ Page Title="" Language="C#" MasterPageFile="~/Admin/Admin.Master" AutoEventWireup="true" CodeBehind="QRCodeManagment.aspx.cs" Inherits="ElectionCampaign.Admin.QRCodeManagment" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    
    <link href="<%= ResolveUrl("~/Content/QRCodeManagment.css") %>" rel="stylesheet" />

    <script src="https://cdnjs.cloudflare.com/ajax/libs/qrcodejs/1.0.0/qrcode.min.js"></script>

    <script type="text/javascript">
        var qrHiddenFieldId = '<%= hfQRUrl.ClientID %>';
    </script>

    <script src="<%= ResolveUrl("~/Scripts/QRCodeManagment.js?v=2") %>"></script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <div class="qr-management-page">

    <div class="qr-page-header">
        <h2>QR Code Management</h2>
        <p>Create and manage event registration QR codes.</p>
    </div>

    <div class="qr-container">

        <h2 class="qr-title">QR Code Management</h2>
        <asp:HiddenField ID="hfEventDataJson" runat="server" ClientIDMode="Static" />

        <hr />

        <table class="qr-form-table" cellpadding="8" cellspacing="0">

            <colgroup>
                <col style="width: 35%;" />
                <col style="width: 65%;" />
            </colgroup>

            <!-- Event Name -->
            <tr>
                <td>
                    <asp:Label ID="lblEventName" runat="server"
                        Text="Event Name"></asp:Label>
                </td>

                <td>
                    <asp:DropDownList ID="ddlEvent" runat="server"
                        CssClass="qr-input"
                        ClientIDMode="Static"
                        onchange="onQrEventSelected();">
                    </asp:DropDownList>

                    <asp:RequiredFieldValidator ID="rfvEvent"
                        runat="server"
                        ControlToValidate="ddlEvent"
                        InitialValue=""
                        ErrorMessage="Please select an Event."
                        ValidationGroup="QR"
                        ForeColor="Red"
                        Display="Dynamic">
                    </asp:RequiredFieldValidator>
                </td>
            </tr>

            <!-- Event Date -->
            <tr>
                <td>
                    <asp:Label ID="lblEventDate" runat="server"
                        Text="Event Date"></asp:Label>
                </td>

                <td>
                    <asp:TextBox ID="txtEventDate" runat="server"
                        TextMode="Date"
                        CssClass="qr-input"
                        ClientIDMode="Static">
                    </asp:TextBox>

                    <asp:RequiredFieldValidator ID="rfvEventDate"
                        runat="server"
                        ControlToValidate="txtEventDate"
                        ErrorMessage="Please select Event Date."
                        ValidationGroup="QR"
                        ForeColor="Red"
                        Display="Dynamic">
                    </asp:RequiredFieldValidator>
                </td>
            </tr>

            <!-- Event Location -->
            <tr>
                <td>
                    <asp:Label ID="lblEventLocation" runat="server"
                        Text="Event Location"></asp:Label>
                </td>

                <td>
                    <asp:TextBox ID="txtEventLocation" runat="server"
                        CssClass="qr-input"
                        ClientIDMode="Static"
                        placeholder="Enter Event Location"
                        MaxLength="250">
                    </asp:TextBox>

                    <asp:RequiredFieldValidator ID="rfvEventLocation"
                        runat="server"
                        ControlToValidate="txtEventLocation"
                        ErrorMessage="Please enter Event Location."
                        ValidationGroup="QR"
                        ForeColor="Red"
                        Display="Dynamic">
                    </asp:RequiredFieldValidator>
                </td>
            </tr>

            <!-- Event State -->
            <tr>
                <td>
                    <asp:Label ID="lblEventState" runat="server"
                        Text="Event State"></asp:Label>
                </td>

                <td>
                    <asp:DropDownList ID="ddlEventState" runat="server"
                        CssClass="qr-input"
                        ClientIDMode="Static">

                        <asp:ListItem Text="-- Select State / Union Territory --" Value=""></asp:ListItem>
                        
                        <asp:ListItem Text="Arunachal Pradesh" Value="Arunachal Pradesh"></asp:ListItem>                
                        <asp:ListItem Text="Bihar" Value="Bihar"></asp:ListItem>
                        <asp:ListItem Text="Chhattisgarh" Value="Chhattisgarh"></asp:ListItem>                        
                        <asp:ListItem Text="Goa" Value="Goa"></asp:ListItem>
                        <asp:ListItem Text="Gujarat" Value="Gujarat"></asp:ListItem>
                        <asp:ListItem Text="Haryana" Value="Haryana"></asp:ListItem>
                        <asp:ListItem Text="Himachal Pradesh" Value="Himachal Pradesh"></asp:ListItem>                         
                        <asp:ListItem Text="Jharkhand" Value="Jharkhand"></asp:ListItem>              
                        <asp:ListItem Text="Maharashtra" Value="Maharashtra"></asp:ListItem>      
                        <asp:ListItem Text="Punjab" Value="Punjab"></asp:ListItem>
                        <asp:ListItem Text="Rajasthan" Value="Rajasthan"></asp:ListItem>                 
                        <asp:ListItem Text="Uttar Pradesh" Value="Uttar Pradesh"></asp:ListItem>
                        <asp:ListItem Text="Uttarakhand" Value="Uttarakhand"></asp:ListItem>
                        <asp:ListItem Text="West Bengal" Value="West Bengal"></asp:ListItem>

                    </asp:DropDownList>

                    <asp:RequiredFieldValidator ID="rfvEventState"
                        runat="server"
                        ControlToValidate="ddlEventState"
                        InitialValue=""
                        ErrorMessage="Please select Event State."
                        ValidationGroup="QR"
                        ForeColor="Red"
                        Display="Dynamic">
                    </asp:RequiredFieldValidator>
                </td>
            </tr>

            <!-- Create QR Button -->
            <tr>
                <td colspan="2" align="center">

                    <asp:Button ID="btnCreateQR" runat="server"
                        Text="Create QR"
                        CssClass="qr-create-button"
                        OnClick="btnCreateQR_Click"
                        ValidationGroup="QR" />

                </td>
            </tr>

        </table>

        <!-- QR Code Result -->
        <asp:Panel ID="pnlQR" runat="server" Visible="false"
            CssClass="qr-result-panel">

            <hr />

            <h3>Generated QR Code</h3>

            <div id="qrcode" class="qr-image"></div>

            <asp:HiddenField ID="hfQRUrl" runat="server" />
            <asp:HiddenField ID="hfEventID" runat="server" />

            <asp:Label ID="lblQRDetails" runat="server"
                CssClass="qr-details">
            </asp:Label>

            <br />

            <asp:Button ID="btnShareHome" runat="server"
                Text="Share to Home Page"
                CssClass="qr-share-button"
                OnClick="btnShareHome_Click"
                CausesValidation="false" />

        </asp:Panel>

        <!-- Message -->
        <div class="qr-message">
            <asp:Label ID="lblMessage" runat="server"></asp:Label>
        </div>

    </div>

</div>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="scripts" runat="server">

   


    

    <script type="text/javascript">
        window.onload = function () {
            if (typeof generateQR === "function") {
                generateQR();
            }
        };
    </script>

</asp:Content>
