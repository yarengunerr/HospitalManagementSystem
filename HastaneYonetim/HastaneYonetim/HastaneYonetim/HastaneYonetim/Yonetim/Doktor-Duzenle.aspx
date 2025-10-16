<%@ Page Title="" Language="C#" MasterPageFile="~/Yonetim/Yonetim.Master" AutoEventWireup="true" CodeBehind="Doktor-Duzenle.aspx.cs" Inherits="HastaneYonetim.Yonetim.Doktor_Duzenle" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <script type="text/javascript">
        window.onload = function () {
            <%=script %>
        };
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <section class="content">
        <div class="card">
            <div class="card-header">
                <h3 class="card-title">Doktor Düzenle</h3>
                <div class="card-tools">
                    <button type="button" class="btn btn-tool" data-card-widget="collapse" title="Collapse"><i class="fas fa-minus"></i></button>
                    <button type="button" class="btn btn-tool" data-card-widget="remove" title="Remove"><i class="fas fa-times"></i></button>
                </div>
            </div>
            <div class="card-body">
                <div class="form-group">
                    <label>Ad</label>
                    <asp:TextBox runat="server" ID="txtDoktorAd" CssClass="form-control"></asp:TextBox>
                </div>
                <div class="form-group">
                    <label>Soyad</label>
                    <asp:TextBox runat="server" ID="txtDoktorSoyad" CssClass="form-control"></asp:TextBox>
                </div>
                <div class="form-group">
                    <label>Uzmanlık Alanı</label>
                    <asp:TextBox runat="server" ID="txtUzmanlik" CssClass="form-control"></asp:TextBox>
                </div>
                <div class="form-group">
                    <label>Çalıştığı Hastane</label>
                    <asp:TextBox runat="server" ID="txtHastane" CssClass="form-control"></asp:TextBox>
                </div>
            </div>
            <div class="card-footer">
                <div class="row">
                    <div class="col-12">
                        <asp:Button runat="server" ID="btnDuzenle" CssClass="btn btn-success btn-submit" Text="Düzenle" OnClick="btnDuzenle_Click" />
                        <a href="/Yonetim/default.aspx" class="btn btn-secondary">Cancel</a>
                    </div>
                </div>
            </div>
        </div>
    </section>
</asp:Content>
