<%@ Page Title="" Language="C#" MasterPageFile="~/Yonetim/Yonetim.Master" AutoEventWireup="true" CodeBehind="Yoneticiler.aspx.cs" Inherits="OzenPres.Yonetim.Yoneticiler" %>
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
        <div class="card">
            <div class="card-header">
                <h3 class="card-title">Yöneticiler</h3>
                <div class="card-tools">
                    <button type="button" class="btn btn-tool" data-card-widget="collapse" title="Collapse"><i class="fas fa-minus"></i></button>
                    <button type="button" class="btn btn-tool" data-card-widget="remove" title="Remove"><i class="fas fa-times"></i></button>
                </div>
            </div>
            <div class="card-body">
                <asp:UpdatePanel runat="server" ID="uPnl">
                    <ContentTemplate>
                        <div class="row mb-4">
                            <div class="col col-lg-12 col-md-12">
                                <div class="row">
                                    <div class="col col-lg-6 col-md-12">
                                        <asp:LinkButton runat="server" ID="btnHepsiniSec" CssClass="btn bg-gradient-secondary btn-block btn-selectall" OnClick="btnHepsiniSec_Click"><i class="fas fa-check"></i> Hepsini Seç</asp:LinkButton>
                                        <asp:LinkButton runat="server" ID="btnHepsiniSil" CssClass="btn bg-gradient-secondary btn-block btn-delete-selected" OnClientClick="return ConfirmDeleteDialog(this, 'Seçilenleri silmek istediğinize emin misiniz?');" OnClick="btnHepsiniSil_Click"><i class="fas fa-ban"></i> Seçilenleri Sil</asp:LinkButton>
                                        <asp:LinkButton runat="server" ID="btnVazgec" CssClass="btn bg-gradient-secondary btn-block btn-giveup" OnClick="btnVazgec_Click"><i class="fas fa-minus-circle"></i> Vazgeç</asp:LinkButton>
                                    </div>
                                    <div class="col col-lg-6 col-md-12">
                                        <a class="btn bg-gradient-secondary btn-block btn-add float-right" href="/Yonetim/Yonetici-Ekle.aspx"><i class="fas fa-plus"></i> Ekle</a>
                                    </div>
                                </div>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-md-12">
                                <asp:GridView ID="grdListe" runat="server" AutoGenerateColumns="False" CssClass="table table-bordered table-striped dt-responsive" PagerStyle-CssClass="dataTables_paginate paging_full_numbers" ClientIDMode="Static">
                                    <RowStyle />
                                    <Columns>
                                        <asp:TemplateField HeaderText="Seç" FooterText="Seç">
                                            <ItemTemplate>
                                                <asp:CheckBox ID="chkSecilen" runat="server" />
                                            </ItemTemplate>
                                            <HeaderStyle Width="10px" />
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Kullanıcı Adı">
                                            <ItemTemplate>
                                                <asp:Label ID="lblKullaniciAdi" runat="server" Text='<%# Bind("KullaniciAdi") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Ad">
                                            <ItemTemplate>
                                                <asp:Label ID="lblAd" runat="server" Text='<%# Bind("Ad") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Soyad">
                                            <ItemTemplate>
                                                <asp:Label ID="lblSoyad" runat="server" Text='<%# Bind("Soyad") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="İşlemler" FooterText="İşlemler" HeaderStyle-Width="10px">
                                            <ItemTemplate>
                                                <a href="Yonetici-Duzenle.aspx?Id=<%# Eval("YoneticiID") %>" class="table-edit-icon"><i class="fas fa-edit"></i></a>
                                                <asp:LinkButton runat="server" ID="btnSil" ToolTip="Sil" CssClass="table-delete-icon" OnClick="btnSil_Click" OnClientClick="return ConfirmDeleteDialog(this, 'Silmek istediğinize emin misiniz?');"><i class="fas fa-trash-alt"></i></asp:LinkButton>
                                            </ItemTemplate>
                                            <HeaderStyle Width="30px"></HeaderStyle>
                                            <ItemStyle HorizontalAlign="Center" />
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Yönetici No" Visible="False">
                                            <ItemTemplate>
                                                <asp:Label ID="lblYoneticiID" runat="server" Text='<%# Bind("YoneticiID") %>' Visible="False"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>
                            </div>
                        </div>
                    </ContentTemplate>
                    <Triggers>
                        <asp:AsyncPostBackTrigger ControlID="grdListe" />
                    </Triggers>
                </asp:UpdatePanel>
            </div>
            <div class="card-footer"></div>
        </div>
    </section>
</asp:Content>
