<%@ Page Title="" Language="C#" MasterPageFile="~/Yonetim/Yonetim.Master" AutoEventWireup="true" CodeBehind="Doktorlar.aspx.cs" Inherits="HastaneYonetim.Yonetim.Doktorlar" %>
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
                <h3 class="card-title">Doktor Yönetimi</h3>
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
                                        <a class="btn bg-gradient-secondary btn-block btn-add float-right" href="/Yonetim/Doktor-Ekle.aspx"><i class="fas fa-plus"></i> Doktor Ekle</a>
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
                                        <asp:TemplateField HeaderText="Ad" FooterText="Ad">
                                            <ItemTemplate>
                                                <asp:Label ID="lblBaslik" runat="server" Text='<%# Bind("Ad") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Soyad">
                                            <ItemTemplate>
                                                <asp:Label ID="lblSoyad" runat="server" Text='<%# Bind("Soyad") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Uzmanlık Alanı">
                                            <ItemTemplate>
                                                <asp:Label ID="lblUzmanlikAlani" runat="server" Text='<%# Bind("UzmanlikAlani") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Çalıştığı Hastane">
                                            <ItemTemplate>
                                                <asp:Label ID="lblCalistigiHastane" runat="server" Text='<%# Bind("CalistigiHastane") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="İşlemler" FooterText="İşlemler" HeaderStyle-Width="10px">
                                            <ItemTemplate>
                                                <a href="Doktor-Duzenle.aspx?Id=<%# Eval("DoktorId") %>" class="table-edit-icon"><i class="fas fa-edit"></i></a>
                                                <asp:LinkButton runat="server" ID="btnSil" ToolTip="Sil" CssClass="table-delete-icon" OnClick="btnSil_Click" OnClientClick="return ConfirmDeleteDialog(this, 'Silmek istediğinize emin misiniz?');"><i class="fas fa-trash-alt"></i></asp:LinkButton>
                                            </ItemTemplate>
                                            <HeaderStyle Width="30px"></HeaderStyle>
                                            <ItemStyle HorizontalAlign="Center" />
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Doktor No" FooterText="Doktor No" Visible="False">
                                            <ItemTemplate>
                                                <asp:Label ID="lblDoktorID" runat="server" Text='<%# Bind("DoktorId") %>' Visible="False"></asp:Label>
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
