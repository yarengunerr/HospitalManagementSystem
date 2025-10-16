<%@ Page Title="" Language="C#" MasterPageFile="~/Yonetim/Yonetim.Master" AutoEventWireup="true" CodeBehind="Rapor-Ekle.aspx.cs" Inherits="HastaneYonetim.Yonetim.Rapor_Ekle" %>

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
                <h3 class="card-title">Rapor Ekle</h3>
                <div class="card-tools">
                    <button type="button" class="btn btn-tool" data-card-widget="collapse" title="Collapse"><i class="fas fa-minus"></i></button>
                    <button type="button" class="btn btn-tool" data-card-widget="remove" title="Remove"><i class="fas fa-times"></i></button>
                </div>
            </div>
            <div class="card-body">

                <div class="form-group">
                    <label>Hasta</label>
                    <asp:DropDownList ID="drpHasta" runat="server" CssClass="form-control select2" data-placeholder="Hasta Seçiniz"></asp:DropDownList>
                </div>
                <div class="form-group">
                    <label for="customFile">Rapor</label>
                    <div class="custom-file">
                        <asp:FileUpload runat="server" ID="uplResim" CssClass="custom-file-input" />
                        <label class="custom-file-label" for="uplResim">Resim Seçiniz</label>
                    </div>
                </div>
            </div>
            <div class="card-footer">
                <div class="row">
                    <div class="col-12">
                        <asp:Button runat="server" ID="btnEkle" CssClass="btn btn-success btn-submit" Text="Ekle" OnClick="btnEkle_Click" />
                        <a href="/Yonetim/default.aspx" class="btn btn-secondary">Cancel</a>
                    </div>
                </div>
            </div>
        </div>
    </section>
</asp:Content>
