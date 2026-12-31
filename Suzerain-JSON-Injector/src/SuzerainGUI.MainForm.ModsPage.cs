using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Text;
using System.Windows.Forms;
using SuzerainTrainer.Mods;

namespace SuzerainTrainer
{
    
    partial class MainForm
    {
        
        Control pageMods;
        ListView lvMods;
        Label lblModsSummary, lblModsNote;
        List<ModStatus> modStatuses = new List<ModStatus>();

        







        internal sealed class ModsPage : IModPage
        {
            readonly MainForm form;
            Control cached;
            internal ModsPage(MainForm f) { form = f; }
            public string GroupTitle { get { return "模组总览（通用）"; } }
            public string PageTitle { get { return "全部模组"; } }
            public bool Installed() { return true; }
            public Control Build()
            {
                if (cached == null) cached = form != null ? form.pageMods : null;
                return cached;
            }
        }

        
        
        
        
        
        
        

        Control BuildModsPage()
        {
            Panel p = new Panel();
            p.Dock = DockStyle.Fill;

            Panel top = new Panel();
            top.Dock = DockStyle.Top;
            top.Height = 38;
            lblModsSummary = new Label();
            lblModsSummary.Left = 10; lblModsSummary.Top = 12; lblModsSummary.AutoSize = true;
            lblModsSummary.ForeColor = Color.DimGray;
            lblModsSummary.Text = "共 0 个已登记模组";
            Button bRefresh = new Button();
            bRefresh.Text = "刷新"; bRefresh.Left = 420; bRefresh.Top = 5; bRefresh.Width = 70;
            Button bVerify = new Button();
            bVerify.Text = "校验"; bVerify.Left = 496; bVerify.Top = 5; bVerify.Width = 70;
            top.Controls.Add(lblModsSummary);
            top.Controls.Add(bRefresh);
            top.Controls.Add(bVerify);

            lvMods = new ListView();
            lvMods.Dock = DockStyle.Fill;
            lvMods.View = View.Details;
            lvMods.FullRowSelect = true;
            lvMods.GridLines = true;
            lvMods.MultiSelect = false;
            lvMods.Columns.Add("名字", 140);
            lvMods.Columns.Add("类型", 66);
            lvMods.Columns.Add("已装/启用", 82);
            lvMods.Columns.Add("版本", 80);
            lvMods.Columns.Add("一致性", 62);
            lvMods.Columns.Add("cfg键数", 48);
            lvMods.Columns.Add("通道/在跑", 100);
            lvMods.Columns.Add("备注", 242);

            Panel bottom = new Panel();
            bottom.Dock = DockStyle.Bottom;
            bottom.Height = 78;
            lblModsNote = new Label();
            lblModsNote.Left = 10; lblModsNote.Top = 4; lblModsNote.Width = 720; lblModsNote.Height = 38;
            lblModsNote.AutoEllipsis = true;
            lblModsNote.ForeColor = Color.DimGray;
            lblModsNote.Text = "选中一行后点下面的按钮：配置项…（改这个模组的 .cfg）/ 停用·启用（改游戏目录里的文件）/ 打开数据目录。";
            Button bCfg = new Button();
            bCfg.Text = "配置项…"; bCfg.Left = 10; bCfg.Top = 46; bCfg.Width = 84;
            Button bToggle = new Button();
            bToggle.Text = "停用/启用"; bToggle.Left = 102; bToggle.Top = 46; bToggle.Width = 96;
            Button bData = new Button();
            bData.Text = "打开数据目录"; bData.Left = 206; bData.Top = 46; bData.Width = 112;
            bottom.Controls.Add(lblModsNote);
            bottom.Controls.Add(bCfg);
            bottom.Controls.Add(bToggle);
            bottom.Controls.Add(bData);

            
            p.Controls.Add(lvMods);
            p.Controls.Add(top);
            p.Controls.Add(bottom);

            bRefresh.Click += delegate { RefreshModsPage(); };
            bVerify.Click += delegate { VerifyModsPage(); };
            bCfg.Click += delegate { OpenCfgForSelectedMod(); };
            bToggle.Click += delegate { ToggleSelectedMod(); };
            bData.Click += delegate { OpenDataDirForSelectedMod(); };
            lvMods.DoubleClick += delegate { OpenCfgForSelectedMod(); };
            lvMods.SelectedIndexChanged += delegate
            {
                ModStatus s = SelectedModStatus();
                if (s == null || s.Descriptor == null) return;
                lblModsNote.Text = s.Descriptor.Note ?? "";
            };

            return p;
        }

        
        void RefreshModsPage()
        {
            if (lvMods == null) return;
            List<ModStatus> list;
            try { list = ModDiscovery.CollectAll(); }
            catch (Exception ex)
            {
                SetStatus("模组状态采集失败：" + ex.Message);
                return;
            }
            modStatuses = list;
            FillModsListView();
        }

        void FillModsListView()
        {
            if (lvMods == null) return;
            lvMods.BeginUpdate();
            lvMods.Items.Clear();
            int installed = 0, enabled = 0;
            bool gameRunning = false;
            for (int i = 0; i < modStatuses.Count; i++)
            {
                ModStatus s = modStatuses[i];
                if (s == null || s.Descriptor == null) continue;
                ModDescriptor d = s.Descriptor;
                ListViewItem it = new ListViewItem(s.DisplayName + (d.IsProbe ? "（非模组）" : ""));
                it.Tag = s.Id;
                it.SubItems.Add(s.KindText);
                
                it.SubItems.Add(s.Installed
                    ? (s.DisabledMarker ? "已装·已停用" : (s.Enabled ? "已装·启用" : "已装·未启用"))
                    : "未装");
                it.SubItems.Add(string.IsNullOrEmpty(s.Version) ? "—" : s.Version);
                it.SubItems.Add(s.ConsistencyText);
                it.SubItems.Add(s.HasCfg ? s.CfgKeys.ToString(CultureInfo.InvariantCulture) : "—");
                it.SubItems.Add(s.Channel + " / " + s.ActiveText);
                it.SubItems.Add(s.Notes.Count > 0 ? string.Join("；", s.Notes.ToArray()) : "");
                lvMods.Items.Add(it);
                if (s.Installed) installed++;
                if (s.Installed && s.Enabled && !s.DisabledMarker) enabled++;
                
                if (s.ProcessRunning) gameRunning = true;
            }
            lvMods.EndUpdate();
            if (lblModsSummary != null)
                lblModsSummary.Text = "共 " + modStatuses.Count + " 个已登记模组 · 已装 " + installed
                    + " · 启用 " + enabled + " · Suzerain 进程：" + (gameRunning ? "在跑" : "没在跑");
        }

        
        ModStatus SelectedModStatus()
        {
            if (lvMods == null || lvMods.SelectedItems.Count == 0) return null;
            string id = lvMods.SelectedItems[0].Tag as string;
            if (string.IsNullOrEmpty(id)) return null;
            for (int i = 0; i < modStatuses.Count; i++)
            {
                ModStatus s = modStatuses[i];
                if (s != null && string.Equals(s.Id, id, StringComparison.OrdinalIgnoreCase)) return s;
            }
            return null;
        }

        

        void OpenCfgForSelectedMod()
        {
            ModStatus s = SelectedModStatus();
            if (s == null) { SetStatus("请先在列表里选中一个模组"); return; }
            ModDescriptor d = s.Descriptor;
            if (!d.HasCfg)
            {
                SetStatus(d.DisplayName + " 没有 BepInEx .cfg（不是配置类模组）");
                return;
            }
            try
            {
                ModCfgFile file = ModCfg.LoadFile(s.CfgPath, d.Id);
                if (!file.Ok)
                {
                    SetStatus("读不到 cfg：" + (string.IsNullOrEmpty(file.ReadError) ? s.CfgPath : file.ReadError));
                    return;
                }
                using (Form f = BuildCfgEditorDialog(file, d))
                {
                    f.ShowDialog(this);
                }
            }
            catch (Exception ex) { SetStatus("打开配置项失败：" + ex.Message); }
            RefreshModsPage();
        }

        




        Form BuildCfgEditorDialog(ModCfgFile file, ModDescriptor d)
        {
            Form f = new Form();
            f.Text = "配置项 · " + d.DisplayName;
            f.FormBorderStyle = FormBorderStyle.Sizable;
            f.StartPosition = FormStartPosition.CenterParent;
            f.ClientSize = new Size(860, 540);
            f.MinimumSize = new Size(620, 380);
            f.Font = Font;

            Label head = new Label();
            head.Dock = DockStyle.Top;
            head.Height = 34;
            head.Padding = new Padding(10, 8, 10, 0);
            head.ForeColor = Color.DimGray;
            head.Text = "cfg：" + file.Path + "　（只改已存在的键；写前自动备份 .bak-injector；游戏在运行时拒绝写）";

            ListView lv = new ListView();
            lv.Dock = DockStyle.Fill;
            lv.View = View.Details;
            lv.FullRowSelect = true;
            lv.GridLines = true;
            lv.MultiSelect = false;
            lv.Columns.Add("键（段.键）", 230);
            lv.Columns.Add("当前值", 130);
            lv.Columns.Add("类型", 70);
            lv.Columns.Add("说明", 380);

            Panel foot = new Panel();
            foot.Dock = DockStyle.Bottom;
            foot.Height = 42;
            Button btnEdit = new Button();
            btnEdit.Text = "修改选中项"; btnEdit.Left = 10; btnEdit.Top = 8; btnEdit.Width = 110;
            Button btnApply = new Button();
            btnApply.Text = "写入 cfg"; btnApply.Left = 128; btnApply.Top = 8; btnApply.Width = 100;
            Button btnReload = new Button();
            btnReload.Text = "重新读取"; btnReload.Left = 236; btnReload.Top = 8; btnReload.Width = 100;
            Button btnClose = new Button();
            btnClose.Text = "关闭"; btnClose.Left = 344; btnClose.Top = 8; btnClose.Width = 80;
            btnClose.DialogResult = DialogResult.Cancel;
            foot.Controls.Add(btnEdit);
            foot.Controls.Add(btnApply);
            foot.Controls.Add(btnReload);
            foot.Controls.Add(btnClose);

            f.Controls.Add(lv);
            f.Controls.Add(head);
            f.Controls.Add(foot);
            f.CancelButton = btnClose;

            Dictionary<string, string> pending = new Dictionary<string, string>(StringComparer.Ordinal);
            FillCfgEditorList(lv, file);

            EventHandler edit = delegate
            {
                if (lv.SelectedItems.Count == 0) return;
                ListViewItem it = lv.SelectedItems[0];
                CfgEntry e = it.Tag as CfgEntry;
                if (e == null) return;
                string cur = it.SubItems[1].Text;
                string nv;
                if (e.IsBool)
                {
                    nv = string.Equals(cur.Trim(), "true", StringComparison.OrdinalIgnoreCase) ? "false" : "true";
                }
                else
                {
                    nv = InputBox("修改配置项", e.FullPath + "  (当前=" + cur + ")", cur);
                    if (nv == null) return;
                }
                it.SubItems[1].Text = nv;
                pending[e.FullPath] = nv;
                SetStatus("待写入：" + e.FullPath + " = " + nv + "（还没写盘，点「写入 cfg」）");
            };
            btnEdit.Click += edit;
            lv.DoubleClick += edit;

            btnReload.Click += delegate
            {
                pending.Clear();
                ModCfgFile fresh = ModCfg.LoadFile(file.Path, d.Id);
                if (!fresh.Ok)
                {
                    MessageBox.Show(f, "读不到 cfg：" + (string.IsNullOrEmpty(fresh.ReadError) ? file.Path : fresh.ReadError),
                        "重新读取", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                file = fresh;
                head.Text = "cfg：" + file.Path + "　（只改已存在的键；写前自动备份 .bak-injector；游戏在运行时拒绝写）";
                FillCfgEditorList(lv, file);
            };

            btnApply.Click += delegate
            {
                if (pending.Count == 0)
                {
                    MessageBox.Show(f, "还没有改动（双击「当前值」那一列可以改）。", "写入 cfg",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                string reason;
                if (!ModCfg.CanWrite(out reason))
                {
                    MessageBox.Show(f, reason, "现在不能写 cfg", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                StringBuilder sb = new StringBuilder();
                sb.Append("把下面 ").Append(pending.Count).Append(" 项写回 cfg？\n\n");
                foreach (KeyValuePair<string, string> kv in pending)
                    sb.Append("  · ").Append(kv.Key).Append(" = ").Append(kv.Value).Append('\n');
                sb.Append("\n写前会自动留 .bak-injector 备份；文件其余内容原样保留。");
                if (MessageBox.Show(f, sb.ToString(), "确认写入 cfg", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                    return;
                try
                {
                    List<string> skipped;
                    int changed = ModCfg.WriteValues(file, pending, out skipped);
                    string msg = "已写入 " + changed + " 项";
                    if (skipped.Count > 0)
                        msg += "；跳过（cfg 里没有这个键 —— 说明该模组版本没有这一项）：" + string.Join("，", skipped.ToArray());
                    SetStatus(msg);
                    pending.Clear();
                    ModCfgFile fresh2 = ModCfg.LoadFile(file.Path, d.Id);
                    if (fresh2.Ok) { file = fresh2; FillCfgEditorList(lv, file); }
                    MessageBox.Show(f, msg, "写入完成", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    SetStatus("写 cfg 失败：" + ex.Message);
                    MessageBox.Show(f, "写 cfg 失败：" + ex.Message, "失败", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            };

            return f;
        }

        void FillCfgEditorList(ListView lv, ModCfgFile file)
        {
            if (lv == null || file == null) return;
            lv.BeginUpdate();
            lv.Items.Clear();
            for (int i = 0; i < file.Entries.Count; i++)
            {
                CfgEntry e = file.Entries[i];
                ListViewItem it = new ListViewItem(e.FullPath);
                it.Tag = e;
                it.SubItems.Add(e.Value ?? "");
                it.SubItems.Add(string.IsNullOrEmpty(e.Type) ? "?" : e.Type);
                it.SubItems.Add(e.Label == e.Key ? "" : e.Label);
                lv.Items.Add(it);
            }
            lv.EndUpdate();
        }

        

        void ToggleSelectedMod()
        {
            ModStatus s = SelectedModStatus();
            if (s == null) { SetStatus("请先在列表里选中一个模组"); return; }
            
            bool enable = !(s.Installed && s.Enabled && !s.DisabledMarker);
            string verb = enable ? "启用" : "停用";
            try
            {
                ModOpResult plan = ModOperations.SetEnabled(s.Id, enable, true);
                if (!plan.Ok)
                {
                    SetStatus(verb + " " + s.Id + " 无法进行：" + plan.Error);
                    MessageBox.Show(this, verb + " " + s.Id + " 无法进行：\n\n" + plan.Error, "不能" + verb,
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (plan.Plan.Count == 0)
                {
                    string w = plan.Warnings.Count > 0
                        ? string.Join("；", plan.Warnings.ToArray()) : "已经是目标状态";
                    lblModsNote.Text = verb + " " + s.Id + "：" + w;
                    SetStatus(verb + " " + s.Id + "：" + w);
                    return;
                }
                StringBuilder sb = new StringBuilder();
                sb.Append(verb).Append(' ').Append(s.Id).Append("？\n\n将要做的：\n");
                for (int i = 0; i < plan.Plan.Count; i++) sb.Append("  · ").Append(plan.Plan[i]).Append('\n');
                if (plan.Warnings.Count > 0)
                {
                    sb.Append("\n注意（未验证 / 风险）：\n");
                    for (int i = 0; i < plan.Warnings.Count; i++) sb.Append("  ⚠ ").Append(plan.Warnings[i]).Append('\n');
                }
                sb.Append("\n点「是」才会真正改游戏目录里的文件。");
                if (MessageBox.Show(this, sb.ToString(), "确认" + verb, MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                {
                    SetStatus("已取消" + verb + "：" + s.Id);
                    return;
                }
                ModOpResult done = ModOperations.SetEnabled(s.Id, enable, false);
                StringBuilder note = new StringBuilder();
                note.Append(verb).Append(' ').Append(s.Id).Append(done.Ok ? " 完成" : " 失败");
                if (!string.IsNullOrEmpty(done.Error)) note.Append(" · ").Append(done.Error);
                if (done.Done.Count > 0) note.Append("\n已做：").Append(string.Join("；", done.Done.ToArray()));
                if (done.Warnings.Count > 0) note.Append("\n注意：").Append(string.Join("；", done.Warnings.ToArray()));
                lblModsNote.Text = note.ToString();
                SetStatus(verb + " " + s.Id + (done.Ok ? " 完成" : " 失败：" + done.Error));
                RefreshModsPage();
            }
            catch (Exception ex)
            {
                SetStatus(verb + " " + s.Id + " 异常：" + ex.Message);
            }
        }

        

        void OpenDataDirForSelectedMod()
        {
            ModStatus s = SelectedModStatus();
            if (s == null) { SetStatus("请先在列表里选中一个模组"); return; }
            if (string.IsNullOrEmpty(s.DataDir))
            {
                SetStatus(s.Descriptor.DisplayName + " 没有数据目录（它的配置面就是 .cfg）");
                return;
            }
            if (!Directory.Exists(s.DataDir))
            {
                SetStatus("数据目录不存在：" + s.DataDir);
                return;
            }
            try
            {
                Process.Start("explorer.exe", "\"" + s.DataDir + "\"");
                SetStatus("已打开数据目录：" + s.DataDir);
            }
            catch (Exception ex) { SetStatus("打开数据目录失败：" + ex.Message); }
        }

        

        void VerifyModsPage()
        {
            try
            {
                List<string> problems = ModOperations.Verify();
                if (problems == null || problems.Count == 0)
                {
                    lblModsNote.Text = "校验：全绿（没有发现问题）。";
                    SetStatus("模组校验：全绿");
                    return;
                }
                StringBuilder shortNote = new StringBuilder();
                shortNote.Append("校验发现 ").Append(problems.Count).Append(" 个问题：");
                for (int i = 0; i < problems.Count && i < 2; i++) shortNote.Append("\n  · ").Append(problems[i]);
                if (problems.Count > 2) shortNote.Append("\n  · …（共 ").Append(problems.Count).Append(" 条，详见弹窗）");
                lblModsNote.Text = shortNote.ToString();
                SetStatus("模组校验：发现 " + problems.Count + " 个问题");

                StringBuilder all = new StringBuilder();
                all.Append("校验发现 ").Append(problems.Count).Append(" 个问题：\n\n");
                for (int i = 0; i < problems.Count; i++) all.Append("  · ").Append(problems[i]).Append('\n');
                MessageBox.Show(this, all.ToString(), "模组校验", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                lblModsNote.Text = "校验失败：" + ex.Message;
                SetStatus("模组校验失败：" + ex.Message);
            }
        }
    }
}
