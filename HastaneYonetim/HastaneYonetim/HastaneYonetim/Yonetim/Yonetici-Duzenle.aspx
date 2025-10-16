<%@ Page Title="" Language="C#" MasterPageFile="~/Yonetim/Yonetim.Master" AutoEventWireup="true" CodeBehind="Yonetici-Duzenle.aspx.cs" Inherits="OzenPres.Yonetim.Yonetici_Duzenle" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <script type="text/javascript">
        window.onload = function () {
            <%=script %>
        };
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:ScriptManager ID="ScriptManager1" runat="server" />
    <section class="content">
        <div class="row">
            <div class="col-12">
                <div class="card">
                    <div class="card-header">
                        <h3 class="card-title">Yönetici Düzenle</h3>
                        <div class="card-tools">
                            <button type="button" class="btn btn-tool" data-card-widget="collapse" title="Collapse"><i class="fas fa-minus"></i></button>
                            <button type="button" class="btn btn-tool" data-card-widget="remove" title="Remove"><i class="fas fa-times"></i></button>
                        </div>
                    </div>
                    <div class="card-body">
                        <div class="row form-group">
                            <div class="col-lg-6 col-12">
                                <div class="form-group">
                                    <label>Ad</label>
                                    <asp:TextBox runat="server" ID="txtName" CssClass="form-control"></asp:TextBox>
                                </div>
                            </div>
                            <div class="col-lg-6 col-12">
                                <div class="form-group">
                                    <label>Soyad</label>
                                    <asp:TextBox runat="server" ID="txtSurname" CssClass="form-control"></asp:TextBox>
                                </div>
                            </div>
                        </div>
                        <div class="row form-group">
                            <div class="col-lg-6 col-12">
                                <div class="form-group">
                                    <label>Kullanıcı Adı</label>
                                    <asp:TextBox runat="server" ID="txtUsername" CssClass="form-control"></asp:TextBox>
                                </div>
                            </div>
                            <div class="col-lg-6 col-12">
                                <div class="form-group">
                                    <label>Şifre</label>
                                    <asp:TextBox runat="server" ID="txtPassword2" CssClass="form-control"></asp:TextBox>
                                    <asp:Label ID="lblPassword" runat="server" Visible="False"></asp:Label>
                                </div>
                            </div>
                        </div>
                        <asp:Label runat="server" ID="lblUserID" Visible="false"></asp:Label>
                    </div>
                </div>
            </div>
        </div>
        <div class="row">
            <div class="col-12">
                <div class="card">
                    <div class="card-footer">
                        <div class="row">
                            <div class="col-12">
                                <div class="float-right">
                                    <asp:Button runat="server" ID="btnDuzenle" CssClass="btn btn-success btn-submit" Text="Düzenle" OnClick="btnDuzenle_Click" />
                                    <a href="/Yonetici/default.aspx" class="btn btn-secondary">Cancel</a>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </section>
</asp:Content>
