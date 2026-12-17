<%@ Page Title="Contact" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Contact.aspx.cs" Inherits="ElectionCampaign.Contact" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
    <main aria-labelledby="title">
        <h2 id="title">Contact &amp; Website Information</h2>
        <p>Welcome to the BJP Nikay Prakoshth, Uttarakhand campaign website. Use this portal to browse campaign updates, find upcoming events, and access online registration.</p>

        <section aria-labelledby="website-help-title">
            <h3 id="website-help-title">How can we help?</h3>
            <ul>
                <li><a href="Home.aspx">Visit the campaign home page</a> <span>for the latest highlights and updates.</span></li>
                <li><a href="Home.aspx#latest-updates">Browse campaign events</a> <span>for programme information.</span></li>
                <li><a href="UserRegistration.aspx?mode=qr&amp;eventId=1">Open online registration</a> <span>to register for the campaign.</span></li>
            </ul>
        </section>

        <section aria-labelledby="portal-support-title">
            <h3 id="portal-support-title">Portal support</h3>
            <p>For help with registration or using information on this website, please contact the campaign team through its official communication channels. Event-specific details are provided on each event listing.</p>
        </section>
    </main>
</asp:Content>
