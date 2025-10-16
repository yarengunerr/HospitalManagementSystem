<%@ Page Title="" Language="C#" MasterPageFile="~/Yonetim/Yonetim.Master" AutoEventWireup="true" CodeBehind="Randevu-Ekle.aspx.cs" Inherits="HastaneYonetim.Yonetim.Randevu_Ekle" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">

    <script src="https://cdnjs.cloudflare.com/ajax/libs/jquery-timepicker/1.10.0/jquery.timepicker.js"></script>
    <link href="https://cdnjs.cloudflare.com/ajax/libs/jquery-timepicker/1.10.0/jquery.timepicker.min.css" rel="stylesheet" />
    <script type="text/javascript">
        window.onload = function () {
            <%=script %>
        };

        $(document).ready(function () {


            $("#ContentPlaceHolder1_txtRandevuGun").datepicker({
                 dateFormat: "yy-mm-dd" 
            });
            $("#ContentPlaceHolder1_txtRandevuSaat").timepicker({
                'timeFormat': 'H:i'
            });
        });
    </script>
    <style>
        .ui-datepicker {
            background-color: #e3d1d1 !important;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:ScriptManager runat="server" ID="scriptManager1"></asp:ScriptManager>
    <section class="content">
        <div class="card">
            <div class="card-header">
                <h3 class="card-title">Randevu Ekle</h3>
                <div class="card-tools">
                    <button type="button" class="btn btn-tool" data-card-widget="collapse" title="Collapse"><i class="fas fa-minus"></i></button>
                    <button type="button" class="btn btn-tool" data-card-widget="remove" title="Remove"><i class="fas fa-times"></i></button>
                </div>
            </div>
            <div class="card-body">
                <asp:UpdatePanel ID="UpdatePanel1" runat="server">

                    <ContentTemplate>
                        

                <div class="form-group">
                    <label>Bölüm</label>
                    <asp:DropDownList ID="drpBolum" runat="server" CssClass="form-control select2" data-placeholder="Bölüm Seçiniz" AutoPostBack="true" OnSelectedIndexChanged="drpBolum_SelectedIndexChanged"></asp:DropDownList>
                </div>
                <div class="form-group" id="divDoktor" runat="server">
                    <label>Doktor</label>
                    <asp:DropDownList ID="drpDoktor" runat="server" CssClass="form-control select2" data-placeholder="Doktor Seçiniz"></asp:DropDownList>
                </div>
                    </ContentTemplate>
                    <Triggers>
                        <asp:AsyncPostBackTrigger ControlID="drpBolum" EventName="SelectedIndexChanged" />
                    </Triggers>
                </asp:UpdatePanel>
                <div class="form-group">
                    <label>Hasta</label>
                    <asp:DropDownList ID="drpHasta" runat="server" CssClass="form-control select2" data-placeholder="Hasta Seçiniz"></asp:DropDownList>
                </div>
                <div class="form-group">
                    <label>Gün</label>
                    <asp:TextBox ID="txtRandevuGun" runat="server" CssClass="form-control back"></asp:TextBox>
                </div>
                <div class="form-group">
                    <label>Saat</label>
                    <asp:TextBox ID="txtRandevuSaat" runat="server" CssClass="form-control back"></asp:TextBox>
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
