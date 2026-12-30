<%@ Page Title="" Language="C#" MasterPageFile="~/Layout1.Master" AutoEventWireup="true" CodeBehind="UserProfile.aspx.cs" Inherits="Yankı.UserProfile" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style type="text/css">
        .user-profile {
            max-width: 600px;
            margin: 24px auto;
            padding: 24px;
            text-align: center;
            border: 1px solid rgba(128, 128, 128, 0.3);
            border-radius: 16px;
        }

        .user-profile img {
            width: 110px;
            height: 110px;
            border-radius: 50%;
            object-fit: cover;
        }

        .user-profile-name {
            display: block;
            margin: 12px 0;
            font-size: 20px;
            font-weight: 700;
        }

        .user-profile-stats {
            margin-top: 12px;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:DataList ID="DataList2" runat="server" RepeatLayout="Flow">
        <ItemTemplate>
            <div class="user-profile">
                <img src='<%#: Eval("ProfileImage") %>' alt="Profil" onerror="this.src='https://ui-avatars.com/api/?name=User&background=cfd9de'" />
                <span class="user-profile-name">@<%#: Eval("Username") %></span>
                <div><%#: Eval("Bio") %></div>
                <div class="user-profile-stats">
                    <strong><%#: Eval("TakipEdilen") %></strong> Takip Edilen
                    &nbsp;
                    <strong><%#: Eval("TakipciSayisi") %></strong> Takipçi
                </div>
            </div>
        </ItemTemplate>
    </asp:DataList>
    <asp:Label ID="lblBulunamadi" runat="server" CssClass="user-profile" Text="Kullanıcı bulunamadı." Visible="false"></asp:Label>
</asp:Content>
