<%@ Page Title="" Language="C#" MasterPageFile="~/Yonetim/Yonetim.Master" AutoEventWireup="true" CodeBehind="Randevular.aspx.cs" Inherits="HastaneYonetim.Yonetim.Randevular" %>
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
                <h3 class="card-title">Randevu Yönetimi</h3>
                <div class="card-tools">
                    <button type="button" class="btn btn-tool" data-card-widget="collapse" title="Collapse"><i class="fas fa-minus"></i></button>
                    <button type="button" class="btn btn-tool" data-card-widget="remove" title="Remove"><i class="fas fa-times"></i></button>
                </div>
            </div>
            <div class="card-body">
                <asp:UpdatePanel runat="server" ID="uPnlList">
                    <ContentTemplate>
                        <div class="row mb-4">
                            <div class="col col-lg-12 col-md-12">
                                <div class="row">
                                    <div class="col col-lg-8 col-md-12">
                                    </div>
                                    <div class="col col-lg-4 col-md-12">
                                        <a class="btn bg-gradient-secondary btn-block btn-add float-right" href="/Yonetim/Randevu-Ekle.aspx"><i class="fas fa-plus"></i> Randevu Ekle</a>
                                    </div>
                                </div>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-md-12">
                                <div class="position-absolute" style="width: 100%; height: 100%;">
                                    <asp:UpdateProgress id="updateProgress" runat="server">
                                        <ProgressTemplate>
                                            <div class="loader-black">
                                                <div class="loader-top">
                                                    <img src="img/loading.gif" alt="Yükleniyor" title="Yükleniyor" /> <label> Yükleniyor...</label>
                                                </div>
                                            </div>
                                        </ProgressTemplate>
                                    </asp:UpdateProgress>
                                </div>
                                <asp:GridView ID="grdListe" runat="server" AutoGenerateColumns="False" CssClass="table table-bordered table-striped dt-responsive " ClientIDMode="Static">
                                    <RowStyle />
                                    <Columns>
                                        <asp:TemplateField HeaderText="Hasta Adı" FooterText="Hasta Adı">
                                            <ItemTemplate>
                                                <asp:Label ID="lblHasta" runat="server" Text='<%# Bind("HastaAd") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Doktor Adı">
                                            <ItemTemplate>
                                                <asp:Label ID="lblDoktor" runat="server" Text='<%# Bind("DoktorAd") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Bölüm">
                                            <ItemTemplate>
                                                <asp:Label ID="lblBolum" runat="server" Text='<%# Bind("Bolum") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Gün">
                                            <ItemTemplate>
                                                <asp:Label ID="lblGun" runat="server" Text='<%# Bind("RandevuGun") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="İşlemler" FooterText="İşlemler" HeaderStyle-Width="10px">
                                            <ItemTemplate>
                                                <a href="Randevu-Duzenle.aspx?Id=<%# Eval("RandevuId") %>" class="table-edit-icon"><i class="fas fa-edit"></i></a>
                                                <asp:LinkButton runat="server" ID="btnSil" ToolTip="Sil" CssClass="table-delete-icon" OnClick="btnSil_Click" OnClientClick="return ConfirmDeleteDialog(this, 'Silmek istediğinize emin misiniz?');"><i class="fas fa-trash-alt"></i></asp:LinkButton>
                                            </ItemTemplate>
                                            <HeaderStyle Width="30px"></HeaderStyle>
                                            <ItemStyle HorizontalAlign="Center" />
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Randevu No" FooterText="Randevu No" Visible="False">
                                            <ItemTemplate>
                                                <asp:Label ID="lblRandevuID" runat="server" Text='<%# Bind("RandevuId") %>' Visible="False"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>
                            </div>
                        </div>
                    </ContentTemplate>
                    <Triggers>
                    </Triggers>
                </asp:UpdatePanel>
            </div>
            <div class="card-footer"></div>
        </div>
    </section>
</asp:Content>
