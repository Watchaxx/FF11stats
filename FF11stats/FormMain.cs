using System.Text.Json;
using static FF11stats.Program;

namespace FF11stats
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();

            SuspendLayout();
            Icon = Resource1.logo1;
            if( string.IsNullOrWhiteSpace( edit ) is true ) {
                SetTitle();
                ChangeStatus( "Ready" );
            } else {
                SetTitle( edit.Split( '\\' )[^1] );
                ChangeStatus( $"Load from {edit}" );
                VerifyEmiCompNum();
            }
            label1.Text = cd.Name;
#if DEBUG
            if( MessageBox.Show( "Itm chk?", "DBG", MessageBoxButtons.YesNo ) is DialogResult.Yes ) {
                try {
                    DisplayStrings ds = new();
                    Dictionary<ushort, string> test = new( ds.StorageSlip01 );

                    test = test.Concat( ds.StorageSlip02 ).Concat( ds.StorageSlip03 ).ToDictionary();
                    test = test.Concat( ds.StorageSlip04 ).Concat( ds.StorageSlip05 ).ToDictionary();
                    test = test.Concat( ds.StorageSlip06 ).Concat( ds.StorageSlip07 ).ToDictionary();
                    test = test.Concat( ds.StorageSlip08 ).Concat( ds.StorageSlip09 ).Concat( ds.StorageSlip10 ).ToDictionary();
                    test = test.Concat( ds.StorageSlip11 ).ToDictionary();
                    test = test.Concat( ds.StorageSlip12 ).Concat( ds.StorageSlip13 ).ToDictionary();
                    test = test.Concat( ds.StorageSlip14 ).ToDictionary();
                    test = test.Concat( ds.StorageSlip15 ).Concat( ds.StorageSlip16 ).ToDictionary();
                    test = test.Concat( ds.StorageSlip17 ).Concat( ds.StorageSlip18 ).ToDictionary();
                    test = test.Concat( ds.StorageSlip19 ).ToDictionary();
                    test = test.Concat( ds.StorageSlip20 ).Concat( ds.StorageSlip21 ).ToDictionary();
                    test = test.Concat( ds.StorageSlip22 ).Concat( ds.StorageSlip23 ).ToDictionary();
                    test = test.Concat( ds.StorageSlip24 ).Concat( ds.StorageSlip25 ).Concat( ds.StorageSlip32 ).ToDictionary();
                    test = test.Concat( ds.StorageSlip26 ).Concat( ds.StorageSlip27 ).Concat( ds.StorageSlip33 ).ToDictionary();
                    test = test.Concat( ds.StorageSlip28 ).Concat( ds.StorageSlip31 ).ToDictionary();
                    test = test.Concat( ds.StorageSlip29 ).Concat( ds.StorageSlip30 ).ToDictionary();
                    test = test.Concat( ds.EventItemNPC ).ToDictionary();
                } catch( ArgumentException ae ) {
                    MessageBox.Show( ae.Message );
                    Close();
                }
            }
            BackColor = Color.MediumPurple;
#endif
            ResumeLayout();
        }

        private void ChangeStatus( string s )
        {
            toolStripStatusLabel1.Text = $"[{DateTime.Now.ToLongTimeString()}] {s}";
            return;
        }

        public static void LoadJson( string file )
        {
            Utf8JsonReader jr = new( File.ReadAllBytes( file ) );

            cd = JsonSerializer.Deserialize<ChrDat>( ref jr )!;
            return;
        }

        private void SetTitle( string s = "Newcharacter" )
        {
            Text = $"{s} - FF11stats";
            return;
        }

        private void ShowForm( Form form, bool wait = false )
        {
            Cursor = wait ? new( Resource1.loading.GetHicon() ) : Cursors.Default;
            form.ShowDialog();
            form?.Dispose();
            Cursor = Cursors.Default;
            return;
        }

        /// <summary>
        /// エミネンス・レコードのコンプリート数を検証する
        /// </summary>
        private void VerifyEmiCompNum()
        {
            int c = 0;
            DisplayStrings d = new();
            (sbyte[], Dictionary<byte, string>, ToolStripMenuItem)[] e = [
                (cd.EmiTutorialBasics, d.EmiTutorialBasics, toolStripMenuItem101), (cd.EmiTutorialIntermediate, d.EmiTutorialIntermediate, toolStripMenuItem102),
                (cd.EmiTutorialIntermediate2, d.EmiTutorialIntermediate2, toolStripMenuItem194), (cd.EmiTutorialSynthesis, d.EmiTutorialSynthesis, toolStripMenuItem103),
                (cd.EmiTutorialQuests1, d.EmiTutorialQuests1, toolStripMenuItem104), (cd.EmiTutorialArtifact, d.EmiTutorialArtifact, toolStripMenuItem105),
                (cd.EmiTutorialLvlcap, d.EmiTutorialLvlcap, toolStripMenuItem106), (cd.EmiTutorialGrowth, d.EmiTutorialGrowth, toolStripMenuItem195),
                (cd.EmiTutorialStorage, d.EmiTutorialStorage, toolStripMenuItem107), (cd.EmiTutorialWS, d.EmiTutorialWS, toolStripMenuItem108),
                (cd.EmiTutorialRhapsodies, d.EmiTutorialRhapsodies, toolStripMenuItem109), (cd.EmiTutorialSandoria, d.EmiTutorialSandoria, toolStripMenuItem110),
                (cd.EmiTutorialBastok, d.EmiTutorialBastok, toolStripMenuItem111), (cd.EmiTutorialWindurst, d.EmiTutorialWindurst, toolStripMenuItem112),
                (cd.EmiTutorialZilart, d.EmiTutorialZilart, toolStripMenuItem113), (cd.EmiTutorialPromathia, d.EmiTutorialPromathia, toolStripMenuItem114),
                (cd.EmiTutorialAhturhgan, d.EmiTutorialAhturhgan, toolStripMenuItem115), (cd.EmiTutorialAltana, d.EmiTutorialAltana, toolStripMenuItem116),
                (cd.EmiTutorialAdoulin, d.EmiTutorialAdoulin, toolStripMenuItem117),
                (cd.EmiCombatGeneral, d.EmiCombatGeneral, toolStripMenuItem118), (cd.EmiCombatSpoils, d.EmiCombatSpoils, toolStripMenuItem119),
                (cd.EmiCombatOriginalArea, d.EmiCombatOriginalArea, toolStripMenuItem120), (cd.EmiCombatAdoulinArea, d.EmiCombatAdoulinArea, toolStripMenuItem121),
                (cd.EmiCombatZilartArea, d.EmiCombatZilartArea, toolStripMenuItem122), (cd.EmiCombatPromathiaArea, d.EmiCombatPromathiaArea, toolStripMenuItem123),
                (cd.EmiCombatAhturhganArea, d.EmiCombatAhturhganArea, toolStripMenuItem124), (cd.EmiCombatGoddessArea, d.EmiCombatGoddessArea, toolStripMenuItem125),
                (cd.EmiCombatAbysseaArea, d.EmiCombatAbysseaArea, toolStripMenuItem126), (cd.EmiCombatEschaArea, d.EmiCombatEschaArea, toolStripMenuItem127),
                (cd.EmiFishingGeneral, d.EmiFishingGeneral, toolStripMenuItem128), (cd.EmiFishingTenacity, d.EmiFishingTenacity, toolStripMenuItem129),
                (cd.EmiCraftingGeneral, d.EmiCraftingGeneral, toolStripMenuItem130), (cd.EmiCraftingEscutcheonsWoodworking, d.EmiCraftingEscutcheons, toolStripMenuItem131),
                (cd.EmiCraftingEscutcheonsClothcraft, d.EmiCraftingEscutcheons, toolStripMenuItem132), (cd.EmiCraftingEscutcheonsAlchemy, d.EmiCraftingEscutcheons, toolStripMenuItem133),
                (cd.EmiCraftingEscutcheonsBonecraft, d.EmiCraftingEscutcheons, toolStripMenuItem134), (cd.EmiCraftingEscutcheonsCooking, d.EmiCraftingEscutcheons, toolStripMenuItem135),
                (cd.EmiCraftingEscutcheonsGoldsmithing, d.EmiCraftingEscutcheons, toolStripMenuItem136), (cd.EmiCraftingEscutcheonsLeathercraft, d.EmiCraftingEscutcheons, toolStripMenuItem137),
                (cd.EmiCraftingEscutcheonsSmithing, d.EmiCraftingEscutcheons, toolStripMenuItem138),
                (cd.EmiHarvestingGeneral, d.EmiHarvestingGeneral, toolStripMenuItem139), (cd.EmiHarvestingOriginalArea, d.EmiHarvestingOriginalArea, toolStripMenuItem140),
                (cd.EmiHarvestingAdoulinArea, d.EmiHarvestingAdoulinArea, toolStripMenuItem141), (cd.EmiHarvestingZilartArea, d.EmiHarvestingZilartArea, toolStripMenuItem142),
                (cd.EmiHarvestingPromathiaArea, d.EmiHarvestingPromathiaArea, toolStripMenuItem143), (cd.EmiHarvestingAhturhganArea, d.EmiHarvestingAhturhganArea, toolStripMenuItem144),
                (cd.EmiHarvestingGoddessArea, d.EmiHarvestingGoddessArea, toolStripMenuItem145), (cd.EmiHarvestingAbysseaArea, d.EmiHarvestingAbysseaArea, toolStripMenuItem146),
                (cd.EmiContentLairReive, d.EmiContentLairReive, toolStripMenuItem147), (cd.EmiContentColonizationReive, d.EmiContentColonizationReive, toolStripMenuItem148),
                (cd.EmiContentWildskeeperReive, d.EmiContentWildskeeperReive, toolStripMenuItem149), (cd.EmiContentOther, d.EmiContentOther, toolStripMenuItem150),
                (cd.EmiContentDynamis, d.EmiContentDynamis, toolStripMenuItem151), (cd.EmiContentLimbus, d.EmiContentLimbus, toolStripMenuItem152),
                (cd.EmiContentZNM, d.EmiContentZNM, toolStripMenuItem153), (cd.EmiContentVagary, d.EmiContentVagary, toolStripMenuItem154),
                (cd.EmiContentOmen, d.EmiContentOmen, toolStripMenuItem155), (cd.EmiContentOdyssey, d.EmiContentOdyssey, toolStripMenuItem156),
                (cd.EmiContentSortie, d.EmiContentSortie, toolStripMenuItem157),
                (cd.EmiAchievementsJobLevels, d.EmiAchievementsJobLevels, toolStripMenuItem158), (cd.EmiAchievementsFame, d.EmiAchievementsFame, toolStripMenuItem159),
                (cd.EmiUnityWanted, d.EmiUnityWanted, toolStripMenuItem160),
                (cd.EmiVanaversary15, d.EmiVanaversary15, toolStripMenuItem161),
                (cd.EmiFaithAscension, d.EmiFaithAscension, toolStripMenuItem235),
                (cd.EmiOtherRoeQuests1, d.EmiOtherRoeQuests1, toolStripMenuItem162), (cd.EmiOtherRoeQuests2, d.EmiOtherRoeQuests2, toolStripMenuItem163), (cd.EmiOtherRoeQuests3, d.EmiOtherRoeQuests3, toolStripMenuItem164)];

            foreach( (sbyte[] g,Dictionary<byte,string>r, ToolStripMenuItem m) in e ) {
                int t = g.Count( x => x != 0 );

                c += t;
                m.Checked = t == r.Count;
            }
            cd.EmiCompleted = c;
            return;
        }

        private void Button1_Click( object sender, EventArgs e )
        {
            Button b = (Button)sender;

            switch( b.Name ) {
            case "button1":
                toolStripMenuItem23.Checked = 75 <= cd.JoblvlWar;
                toolStripMenuItem24.Checked = 75 <= cd.JoblvlMnk;
                toolStripMenuItem25.Checked = 75 <= cd.JoblvlWhm;
                toolStripMenuItem26.Checked = 75 <= cd.JoblvlBlm;
                toolStripMenuItem27.Checked = 75 <= cd.JoblvlRdm;
                toolStripMenuItem28.Checked = 75 <= cd.JoblvlThf;
                toolStripMenuItem29.Checked = 75 <= cd.JoblvlPld;
                toolStripMenuItem30.Checked = 75 <= cd.JoblvlDrk;
                toolStripMenuItem31.Checked = 75 <= cd.JoblvlBst;
                toolStripMenuItem32.Checked = 75 <= cd.JoblvlBrd;
                toolStripMenuItem33.Checked = 75 <= cd.JoblvlRng;
                toolStripMenuItem34.Checked = 75 <= cd.JoblvlSam;
                toolStripMenuItem35.Checked = 75 <= cd.JoblvlNin;
                toolStripMenuItem36.Checked = 75 <= cd.JoblvlDrg;
                toolStripMenuItem37.Checked = 75 <= cd.JoblvlSmn;
                toolStripMenuItem38.Checked = 75 <= cd.JoblvlBlu;
                toolStripMenuItem39.Checked = 75 <= cd.JoblvlCor;
                toolStripMenuItem40.Checked = 75 <= cd.JoblvlPup;
                toolStripMenuItem41.Checked = 75 <= cd.JoblvlDnc;
                toolStripMenuItem42.Checked = 75 <= cd.JoblvlSch;
                toolStripMenuItem43.Checked = 75 <= cd.JoblvlGeo;
                toolStripMenuItem44.Checked = 75 <= cd.JoblvlRun;
                toolStripMenuItem45.Checked = 99 <= cd.JoblvlWar;
                toolStripMenuItem46.Checked = 99 <= cd.JoblvlMnk;
                toolStripMenuItem47.Checked = 99 <= cd.JoblvlWhm;
                toolStripMenuItem48.Checked = 99 <= cd.JoblvlBlm;
                toolStripMenuItem49.Checked = 99 <= cd.JoblvlRdm;
                toolStripMenuItem50.Checked = 99 <= cd.JoblvlThf;
                toolStripMenuItem51.Checked = 99 <= cd.JoblvlPld;
                toolStripMenuItem52.Checked = 99 <= cd.JoblvlDrk;
                toolStripMenuItem53.Checked = 99 <= cd.JoblvlBst;
                toolStripMenuItem54.Checked = 99 <= cd.JoblvlBrd;
                toolStripMenuItem55.Checked = 99 <= cd.JoblvlRng;
                toolStripMenuItem56.Checked = 99 <= cd.JoblvlSam;
                toolStripMenuItem57.Checked = 99 <= cd.JoblvlNin;
                toolStripMenuItem58.Checked = 99 <= cd.JoblvlDrg;
                toolStripMenuItem59.Checked = 99 <= cd.JoblvlSmn;
                toolStripMenuItem60.Checked = 99 <= cd.JoblvlBlu;
                toolStripMenuItem61.Checked = 99 <= cd.JoblvlCor;
                toolStripMenuItem62.Checked = 99 <= cd.JoblvlPup;
                toolStripMenuItem63.Checked = 99 <= cd.JoblvlDnc;
                toolStripMenuItem64.Checked = 99 <= cd.JoblvlSch;
                toolStripMenuItem65.Checked = 99 <= cd.JoblvlGeo;
                toolStripMenuItem66.Checked = 99 <= cd.JoblvlRun;
                contextMenuStrip1.Show( b, new Point( 0, b.Height ) );
                break;
            case "button2":
                contextMenuStrip10.Show( b, new Point( 0, b.Height ) );
                break;
            case "button3":
                contextMenuStrip9.Show( b, new Point( 0, b.Height ) );
                break;
            case "button4":
                contextMenuStrip4.Show( b, new Point( 0, b.Height ) );
                break;
            case "button5":
                contextMenuStrip5.Show( b, new Point( 0, b.Height ) );
                break;
            case "button6":
                contextMenuStrip6.Show( b, new Point( 0, b.Height ) );
                break;
            case "button7":
                toolStripMenuItem165.Text = $"コンプリート数：{cd.EmiCompleted}";
                contextMenuStrip7.Show( b, new Point( 0, b.Height ) );
                break;
            case "button8":
                contextMenuStrip8.Show( b, new Point( 0, b.Height ) );
                break;
            }
            return;
        }

        private void ToolStripMenuItem2_Click( object sender, EventArgs e )
        {
            using FormNewChr f = new();

            if( f.ShowDialog() is DialogResult.OK ) {
                SetTitle();
                label1.Text = cd.Name;
                ChangeStatus( "Ready" );
            }
            return;
        }

        private void ToolStripMenuItem3_Click( object sender, EventArgs e )
        {
            using OpenFileDialog ofd = new();

            ofd.Filter = "キャラクタ ファイル|*.chr";
            if( ofd.ShowDialog() is DialogResult.OK ) {
                LoadJson( ofd.FileName );
                edit = ofd.FileName;
                SetTitle( ofd.SafeFileName );
                label1.Text = cd.Name;
                ChangeStatus( $"Load from {edit}" );
                VerifyEmiCompNum();
            }
            return;
        }

        private void ToolStripMenuItem4_Click( object sender, EventArgs e )
        {
            if( string.IsNullOrWhiteSpace( edit ) is false ) {
                VerifyEmiCompNum();
                cd.SItems = cd.SItems.OrderBy( x => x ).ToHashSet();
                File.WriteAllBytes( edit, JsonSerializer.SerializeToUtf8Bytes( cd ) );
                ChangeStatus( $"Save to {edit}" );
            } else {
                ToolStripMenuItem5_Click( sender, e );
            }
            return;
        }

        private void ToolStripMenuItem5_Click( object sender, EventArgs e )
        {
            using SaveFileDialog sfd = new();

            sfd.FileName = cd.Name;
            sfd.Filter = "キャラクタ ファイル|*.chr";
            if( sfd.ShowDialog() is DialogResult.OK ) {
                VerifyEmiCompNum();
                cd.SItems = cd.SItems.OrderBy( x => x ).ToHashSet();
                File.WriteAllBytes( sfd.FileName, JsonSerializer.SerializeToUtf8Bytes( cd ) );
                edit = sfd.FileName;
                SetTitle( sfd.FileName.Split( '\\' )[^1] );
                ChangeStatus( $"Save to {edit}" );
            }
            return;
        }

        private void ToolStripMenuItem6_Click( object sender, EventArgs e )
        {
            Application.Exit();
            return;
        }

        private void ToolStripMenuItem8_Click( object sender, EventArgs e )
        {
            using FormVanaClock vc = new();
            vc.ShowDialog();
            return;
        }

        private void ToolStripMenuItem10_Click( object sender, EventArgs e )
        {
            using( AboutBox1 a = new() ) {
                a.ShowDialog();
            }
            return;
        }

        private void ToolStripMenuItem11_Click( object sender, EventArgs e )
        {
            Cursor = new( Resource1.loading.GetHicon() );
            using( FormProfile f = new() ) {
                if( f.ShowDialog() == DialogResult.OK ) {
                    label1.Text = cd.Name;
                }
            }
            Cursor = Cursors.Default;
            return;
        }

        private void ToolStripMenuItem12_Click( object sender, EventArgs e )
        {
            ToolStripMenuItem i = (ToolStripMenuItem)sender;

            switch( i.Name ) {
            case "toolStripMenuItem12":
                ShowForm( new FormJoblvl() );
                break;
            case "toolStripMenuItem13":
                ShowForm( new FormMstlvl() );
                break;
            case "toolStripMenuItem14":
                ShowForm( new FormCombatSkills() );
                break;
            case "toolStripMenuItem15":
                ShowForm( new FormMagicSkills() );
                break;
            case "toolStripMenuItem16":
                ShowForm( new FormSynthSkills(), true );
                break;
            //メリポ
            case "toolStripMenuItem17":
                ShowForm( new FormMeritHpmp() );
                break;
            case "toolStripMenuItem18":
                ShowForm( new FormMeritStatus() );
                break;
            case "toolStripMenuItem19":
                ShowForm( new FormMeritCombatSkills() );
                break;
            case "toolStripMenuItem20":
                ShowForm( new FormMeritMagicSkills() );
                break;
            case "toolStripMenuItem21":
                ShowForm( new FormMeritOthers() );
                break;
            case "toolStripMenuItem22":
                ShowForm( new FormMeritWS() );
                break;
            case "toolStripMenuItem23":
                ShowForm( new FormMerit54( Jobs.War ) );
                break;
            case "toolStripMenuItem24":
                ShowForm( new FormMerit54( Jobs.Mnk ) );
                break;
            case "toolStripMenuItem25":
                ShowForm( new FormMerit54( Jobs.Whm ) );
                break;
            case "toolStripMenuItem26":
                ShowForm( new FormMerit76( Jobs.Blm ) );
                break;
            case "toolStripMenuItem27":
                ShowForm( new FormMerit76( Jobs.Rdm ) );
                break;
            case "toolStripMenuItem28":
                ShowForm( new FormMerit54( Jobs.Thf ) );
                break;
            case "toolStripMenuItem29":
                ShowForm( new FormMerit54( Jobs.Pld ) );
                break;
            case "toolStripMenuItem30":
                ShowForm( new FormMerit54( Jobs.Drk ) );
                break;
            case "toolStripMenuItem31":
                ShowForm( new FormMerit54( Jobs.Bst ) );
                break;
            case "toolStripMenuItem32":
                ShowForm( new FormMerit54( Jobs.Brd ) );
                break;
            case "toolStripMenuItem33":
                ShowForm( new FormMerit54( Jobs.Rng ) );
                break;
            case "toolStripMenuItem34":
                ShowForm( new FormMerit54( Jobs.Sam ) );
                break;
            case "toolStripMenuItem35":
                ShowForm( new FormMerit76( Jobs.Nin ) );
                break;
            case "toolStripMenuItem36":
                ShowForm( new FormMerit54( Jobs.Drg ) );
                break;
            case "toolStripMenuItem37":
                ShowForm( new FormMeritSmn() );
                break;
            case "toolStripMenuItem38":
                ShowForm( new FormMerit54( Jobs.Blu ) );
                break;
            case "toolStripMenuItem39":
                ShowForm( new FormMerit54( Jobs.Cor ) );
                break;
            case "toolStripMenuItem40":
                ShowForm( new FormMerit54( Jobs.Pup ) );
                break;
            case "toolStripMenuItem41":
                ShowForm( new FormMeritDnc() );
                break;
            case "toolStripMenuItem42":
                ShowForm( new FormMeritSch() );
                break;
            case "toolStripMenuItem43":
                ShowForm( new FormMerit54( Jobs.Geo ) );
                break;
            case "toolStripMenuItem44":
                ShowForm( new FormMerit54( Jobs.Run ) );
                break;
            //ジョブポ
            case "toolStripMenuItem45":
                ShowForm( new FormJobPoints( Jobs.War ) );
                break;
            case "toolStripMenuItem46":
                ShowForm( new FormJobPoints( Jobs.Mnk ) );
                break;
            case "toolStripMenuItem47":
                ShowForm( new FormJobPoints( Jobs.Whm ) );
                break;
            case "toolStripMenuItem48":
                ShowForm( new FormJobPoints( Jobs.Blm ) );
                break;
            case "toolStripMenuItem49":
                ShowForm( new FormJobPoints( Jobs.Rdm ) );
                break;
            case "toolStripMenuItem50":
                ShowForm( new FormJobPoints( Jobs.Thf ) );
                break;
            case "toolStripMenuItem51":
                ShowForm( new FormJobPoints( Jobs.Pld ) );
                break;
            case "toolStripMenuItem52":
                ShowForm( new FormJobPoints( Jobs.Drk ) );
                break;
            case "toolStripMenuItem53":
                ShowForm( new FormJobPoints( Jobs.Bst ) );
                break;
            case "toolStripMenuItem54":
                ShowForm( new FormJobPoints( Jobs.Brd ) );
                break;
            case "toolStripMenuItem55":
                ShowForm( new FormJobPoints( Jobs.Rng ) );
                break;
            case "toolStripMenuItem56":
                ShowForm( new FormJobPoints( Jobs.Sam ) );
                break;
            case "toolStripMenuItem57":
                ShowForm( new FormJobPoints( Jobs.Nin ) );
                break;
            case "toolStripMenuItem58":
                ShowForm( new FormJobPoints( Jobs.Drg ) );
                break;
            case "toolStripMenuItem59":
                ShowForm( new FormJobPoints( Jobs.Smn ) );
                break;
            case "toolStripMenuItem60":
                ShowForm( new FormJobPoints( Jobs.Blu ) );
                break;
            case "toolStripMenuItem61":
                ShowForm( new FormJobPoints( Jobs.Cor ) );
                break;
            case "toolStripMenuItem62":
                ShowForm( new FormJobPoints( Jobs.Pup ) );
                break;
            case "toolStripMenuItem63":
                ShowForm( new FormJobPoints( Jobs.Dnc ) );
                break;
            case "toolStripMenuItem64":
                ShowForm( new FormJobPoints( Jobs.Sch ) );
                break;
            case "toolStripMenuItem65":
                ShowForm( new FormJobPoints( Jobs.Geo ) );
                break;
            case "toolStripMenuItem66":
                ShowForm( new FormJobPoints( Jobs.Run ) );
                break;
            //フェイスポイント
            case "toolStripMenuItem191":
            case "toolStripMenuItem192":
            case "toolStripMenuItem193":
                ShowForm( new FormFaithPoints( i ) );
                break;
            case "toolStripMenuItem233":
                ShowForm( new FormItems( i.Name ) );
                break;
            //装備
            case "toolStripMenuItem185":
            case "toolStripMenuItem198":    //預01
            case "toolStripMenuItem199":
            case "toolStripMenuItem200":
            case "toolStripMenuItem201":
            case "toolStripMenuItem202":
            case "toolStripMenuItem203":
            case "toolStripMenuItem204":
            case "toolStripMenuItem205":
            case "toolStripMenuItem206":
            case "toolStripMenuItem207":
            case "toolStripMenuItem208":    //預11
            case "toolStripMenuItem209":
            case "toolStripMenuItem210":
            case "toolStripMenuItem211":
            case "toolStripMenuItem212":
            case "toolStripMenuItem213":
            case "toolStripMenuItem214":
            case "toolStripMenuItem215":
            case "toolStripMenuItem216":
            case "toolStripMenuItem217":
            case "toolStripMenuItem218":    //預21
            case "toolStripMenuItem219":
            case "toolStripMenuItem220":
            case "toolStripMenuItem221":
            case "toolStripMenuItem222":
            case "toolStripMenuItem223":
            case "toolStripMenuItem224":
            case "toolStripMenuItem225":
            case "toolStripMenuItem226":
            case "toolStripMenuItem227":
            case "toolStripMenuItem228":    //預31
            case "toolStripMenuItem229":
            case "toolStripMenuItem230":
            case "toolStripMenuItem236":    //アタッチメント
                ShowForm( new FormItems( i.Name ) );
                break;
            case "toolStripMenuItem231":
                ShowForm( new FormJobSpecificEq() );
                break;
            case "toolStripMenuItem232":
                ShowForm( new FormStorageSearch() );
                break;
            //魔法
            case "toolStripMenuItem67":
                ShowForm( new FormMagicWhite() );
                break;
            case "toolStripMenuItem68":
                ShowForm( new FormMagicBlack() );
                break;
            case "toolStripMenuItem69":
                ShowForm( new FormMagicSongs() );
                break;
            case "toolStripMenuItem70":
                ShowForm( new FormMagicNinjutsu() );
                break;
            case "toolStripMenuItem71":
                ShowForm( new FormMagicSummon() );
                break;
            case "toolStripMenuItem72":
                ShowForm( new FormMagicBlue() );
                break;
            case "toolStripMenuItem73":
                ShowForm( new FormPhantomRoll() );
                break;
            case "toolStripMenuItem74":
                ShowForm( new FormMagicGeomancy() );
                break;
            case "toolStripMenuItem75":
                ShowForm( new FormMagicTrust() );
                break;
            //ミッション
            case "toolStripMenuItem76":
                ShowForm( new FormMissionMi(), true );
                break;
            case "toolStripMenuItem77":
                ShowForm( new FormMissionAs() );
                break;
            case "toolStripMenuItem78":
                ShowForm( new FormMissionCa() );
                break;
            //クエスト
            case "toolStripMenuItem79":
                ShowForm( new FormQuestSd() );
                break;
            case "toolStripMenuItem80":
            case "toolStripMenuItem81":
            case "toolStripMenuItem82":
                ShowForm( new FormQuests( i ) );
                break;
            case "toolStripMenuItem83":
                ShowForm( new FormQuestOt() );
                break;
            case "toolStripMenuItem84":
            case "toolStripMenuItem85":
            case "toolStripMenuItem86":
            case "toolStripMenuItem87":
            case "toolStripMenuItem88":
            case "toolStripMenuItem89":
                ShowForm( new FormQuests( i ) );
                break;
            //エミネンス・レコード
            case "toolStripMenuItem101":    //チュートリアル
            case "toolStripMenuItem102":
            case "toolStripMenuItem194":
            case "toolStripMenuItem103":
            case "toolStripMenuItem104":
            case "toolStripMenuItem105":
            case "toolStripMenuItem106":
            case "toolStripMenuItem195":
            case "toolStripMenuItem107":
            case "toolStripMenuItem108":
            case "toolStripMenuItem109":
            case "toolStripMenuItem110":
            case "toolStripMenuItem111":
            case "toolStripMenuItem112":
            case "toolStripMenuItem113":
            case "toolStripMenuItem114":
            case "toolStripMenuItem115":
            case "toolStripMenuItem116":
            case "toolStripMenuItem117":
            case "toolStripMenuItem118":    //戦闘：広域
            case "toolStripMenuItem119":
            case "toolStripMenuItem120":    //戦闘：エリア別
            case "toolStripMenuItem121":
            case "toolStripMenuItem122":
            case "toolStripMenuItem123":
            case "toolStripMenuItem124":
            case "toolStripMenuItem125":
            case "toolStripMenuItem126":
            case "toolStripMenuItem127":
            case "toolStripMenuItem128":    //釣り
            case "toolStripMenuItem129":
            case "toolStripMenuItem130":    //合成
            case "toolStripMenuItem131":
            case "toolStripMenuItem132":
            case "toolStripMenuItem133":
            case "toolStripMenuItem134":
            case "toolStripMenuItem135":
            case "toolStripMenuItem136":
            case "toolStripMenuItem137":
            case "toolStripMenuItem138":
            case "toolStripMenuItem139":    //採集
            case "toolStripMenuItem140":
            case "toolStripMenuItem141":
            case "toolStripMenuItem142":
            case "toolStripMenuItem143":
            case "toolStripMenuItem144":
            case "toolStripMenuItem145":
            case "toolStripMenuItem146":
            case "toolStripMenuItem147":    //コンテンツ
            case "toolStripMenuItem148":
            case "toolStripMenuItem149":
            case "toolStripMenuItem150":
            case "toolStripMenuItem151":
            case "toolStripMenuItem152":
            case "toolStripMenuItem153":
            case "toolStripMenuItem154":
            case "toolStripMenuItem155":
            case "toolStripMenuItem156":
            case "toolStripMenuItem157":
            case "toolStripMenuItem158":    //アチーブメント
            case "toolStripMenuItem159":
            case "toolStripMenuItem160":    //ユニティ
            case "toolStripMenuItem161":    //アニバーサリ
            case "toolStripMenuItem235":    //フェイスアセンド
            case "toolStripMenuItem162":    //その他
            case "toolStripMenuItem163":
            case "toolStripMenuItem164":
                ShowForm( new FormQuests( i ) );
                break;
            case "toolStripMenuItem237":    //釣果
                ShowForm( new FormItems( i.Name ) );
                break;
            /*
        case "toolStripMenuItem179":
        case "toolStripMenuItem180":
        case "toolStripMenuItem181":
        case "toolStripMenuItem182":
        case "toolStripMenuItem183":
        case "toolStripMenuItem184":
            MessageBox.Show( "工事中(´・ω・｀)" );
            break;
            */
            //移動
            case "toolStripMenuItem167":
            case "toolStripMenuItem168":
            case "toolStripMenuItem169":
            case "toolStripMenuItem170":
            case "toolStripMenuItem171":
                ShowForm( new FormMoveSGHP( i ) );
                break;
            default:
                ChangeStatus( "未実装(´・ω・｀)" );
                break;
            }
            return;
        }

        private void ToolStripMenuItem165_Click( object sender, EventArgs e )
        {
            const string caption = "コンプリート数チェッカー";

            if( MessageBox.Show( $"正しく入力してもコンプリート数がゲーム内の表示と一致しない場合に実行してください。{Environment.NewLine}コンプリート数の整合性チェックと修復をしますか？",
                caption, MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button2 ) is DialogResult.Yes ) {
                VerifyEmiCompNum();
                MessageBox.Show( "完了しました。", caption, MessageBoxButtons.OK, MessageBoxIcon.Information );
            }
            return;
        }

        private void ToolStripMenuItem166_Click( object sender, EventArgs e )
        {
            System.Text.StringBuilder sb = new();

            sb.AppendLine( "・スキルはログに表示される素の値を入力してください。" );
            sb.AppendLine( "・[装備]内アイテム名の英数字記号は半角に統一しています。" );
            sb.AppendLine( "　例：ＦＴマスク+1 → FTマスク+1" );
            sb.AppendLine( "・イベントアイテム保管とモグの預り帳の両方に預けられるアイテムは，モグの預り帳のみとしています。" );
            sb.AppendLine( "・ファントムロールはアビリティですが，習得方法が似ているため魔法に分類しています。" );
            sb.AppendLine( "・エミネンス・レコードはコンプリート数に入る目標のみ掲載しています。" );
            sb.AppendLine( "・エミネンス・レコードの『コンテンツ：リンバス』について，リンバスのリニューアルに伴いゲーム内の目標から削除されましたが，コンプリート数には加算されるため残しています。" );
            MessageBox.Show( $"{sb}", "ヒント", MessageBoxButtons.OK, MessageBoxIcon.Information );
            return;
        }

        private void ToolStripMenuItem173_Click( object sender, EventArgs e )
        {
            ToolStripMenuItem i = (ToolStripMenuItem)sender;
            using( System.Diagnostics.Process p = new() ) {
                p.StartInfo.FileName = SetUrl( i.Name! );
                p.StartInfo.UseShellExecute = true;
                p.Start();
            }
            return;

            static string SetUrl( string s )
            {
                return s switch {
                    "toolStripMenuItem173" => "https://github.com/Watchaxx/FF11stats",
                    "toolStripMenuItem174" => "https://www.playonline.com/ff11/",
                    "toolStripMenuItem175" => "https://wiki.ffo.jp/",
                    "toolStripMenuItem176" => "https://besiege.info/stat_link.htm",
                    _ => throw new ArgumentException( "外部 URL" ),
                };
            }
        }

        private void FormMain_FormClosing( object sender, FormClosingEventArgs e )
        {
            string s = "ファイルに保存しますか？";

            if( string.IsNullOrWhiteSpace( edit ) is false ) {
                s += $"{Environment.NewLine}{Environment.NewLine}{edit}";
            }
            switch( MessageBox.Show( s, "確認", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button3 ) ) {
            case DialogResult.Yes:
                string p = edit;

                if( string.IsNullOrWhiteSpace( edit ) is true ) {
                    using SaveFileDialog sfd = new();

                    sfd.FileName = cd.Name;
                    sfd.Filter = "キャラクタ ファイル|*.chr";
                    if( sfd.ShowDialog() is DialogResult.OK ) {
                        p = sfd.FileName;
                    } else {
                        e.Cancel = true;
                        break;
                    }
                }
                VerifyEmiCompNum();
                cd.SItems = cd.SItems.OrderBy( x => x ).ToHashSet();
                File.WriteAllBytes( p, JsonSerializer.SerializeToUtf8Bytes( cd ) );
                break;
            case DialogResult.Cancel:
                e.Cancel = true;
                break;
            }
            return;
        }
    }
}
