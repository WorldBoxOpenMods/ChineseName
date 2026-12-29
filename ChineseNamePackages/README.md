# 命名风格源文件

修改风格时，从相应目录的 `style.toml` 开始。它列出词池和排列。每个 TSV 都包含对应词池的完整词条。游戏读取生成的 JSON，存档里的引用沿用原有 ID。

| 要修改的内容 | 目录 | 使用方式 |
|---|---|---|
| 地域 | `world/french/` 等 | 每个地域生成一个命名集，合入同一个地域词库 |
| 游戏物种 | `species/dwarf/` 等 | 内置物种规则和可选物种命名集共用这些定义 |
| 共享词池 | `shared/europe/`、`shared/species/` 等 | 风格用 `shared` 指定共享来源 |
| 国风、和风、西幻 | `guofeng/`、`wafuu/`、`fantasy-race/` | 各自生成命名集和词库，西幻用 `[[overrides]]` 区分物种 |
| 其他独立词库 | `books-craft/`、`lineage-chronicle/`、`real-world/` | 只生成词库 |
| 默认华语和西式本地化 | `classic/`、`western-localized/` | 分别定义规则，西式词池仍随默认包发布 |
| 旧版资料 | `legacy/` | 供 `Tools/import_legacy_pack.py` 和历史比对使用，不参与当前生成 |

## 修改词条和排列

以 [矮人](species/dwarf/style.toml) 为例。打开 [given.tsv](species/dwarf/given.tsv) 可以看到所有个体名。新增时按制表符分隔 `group`、`text`、`chinese` 三列。纯中文词条的后两列填相同文字，双语词条分别填原文和译文。同一词池内原文和译文分别去重。可选词库的每个词池至少保留两个词群，每个词群至少两个词条。

`world/style.toml` 和 `species/style.toml` 按 `styles` 数组顺序生成风格。新增风格需同时登记目录名。上级的 `[rules]` 提供默认排列，空数组要求子目录填写。子目录按类别整条替换，数组从左到右为拼接顺序。物种的 `members` 和 `prefixes` 匹配游戏资源 ID，`[individual]` 管普通生物或船只，`[branch]` 管亚种。`common = true` 的人族风格只用于可选物种命名集。

例如，仅让矮人按氏族词根取姓，可在矮人目录添加 `house.tsv`，在已有的 `[pools]` 和 `[rules]` 中分别增加词池和替换人物排列。保留原有的 `given`、`place` 等定义。

```toml
[pools]
house = { label = "矮人宗支词根" }

[rules]
person = [{ id = "surname", pool = "house" }, { id = "given", pool = "given" }]
```

短词池名先在本地查找，再到该风格指定的共享目录查找。若只替换法语格言，在 `world/french/` 添加 `motto.tsv` 并在 `[pools]` 登记 `motto`，英德风格仍使用 `shared/europe/motto.tsv`。也可以用完整词池 ID 明确引用本词库或默认包中的词池。词池标签和别名需全局唯一。人物的 `separator` 依次控制中文和原文的间隔符。

## 姓氏印章配置

在地域、物种或独立命名集的 `style.toml` 中可以指定下列选项。第三方命名包可直接在 JSON 顶层提供同名的 `heraldry` 对象。物种的配置由生成器按现有的 `members` 与 `prefixes` 映射到 `speciesHeraldry`。

```toml
[heraldry]
style = "seal"
palettes = ["ruby", "jade", "wine"]
motifs = ["mountain", "river", "tree", "cloud"]
```

风格名、配色和图案见 [CrestDesign.cs](../Source/Heraldry/Design/CrestDesign.cs) 中的 `Frame`、`Palette`、`Motif`。名称不区分大小写。保留原有风格与调色板 ID。风格控制印面的形状和圆角，调色板映射到[印泥颜色](../Source/Heraldry/Design/SealImpression.cs)。默认印面显示姓氏，`motifs` 仅影响图案模式和缺字时的替代图案。省略 `motifs` 时使用跨文化通用的姓氏图案。显式指定时，从列表中为没有特定义象的姓氏选取图案。配置顺序会影响选取结果。没有匹配项时回退到内置样式。自定义选择优先于自动配置。

运行时通过 `Chinese_Name.Heraldry.HeraldryService.GetSurnameCrest("欧阳", "chinesename:guofeng-set")` 可取得由中文名管理的图标。图标使用 58 × 58 像素，绑定到宽度不超过 16 的小图标时只显示首字。长期显示请在游戏主线程用 `HeraldryService.Bind(image, surname, profile, variant)` 绑定可见的 Unity Image，并在控件重新启用或复用时重新绑定。缓存会复用不再显示的图集位置，调用方不要销毁 Sprite 或写入共享纹理。

## 保持旧存档可用

- 地域、物种和独立词库沿用原来的词库命名空间。目录名、词池名、词群名、规则 ID 和部件 ID 都影响引用，已发布后尽量只追加。物种前缀的顺序也参与规则 ID 编号。
- 这些词库的词条 ID 按原文及不同于原文的译文生成，与行号无关。改写内容会生成新 ID。移动原有词条到不同词群也可能改变旧语言的偏好。
- 默认包及西式本地化用 `pool / group / text / chinese / order` 五列，同类小词池可共用一张表。词条 ID 由词池和原文决定。`group` 可用逗号列出多个已登记词群，未分组填 `-`。保留已发布行的 `order` 以复原跨词池的输出顺序，新词填 `-`。这两套风格的 `[[rules.person]]` 等规则保留完整条件、优先级和部件字段。
- 修改已发布风格时先保留旧的生成结果。只整理目录时，两条 `--check` 都应该直接通过。若确实需要修改内容，再运行生成命令并审查差异。

## 从仓库根目录构建

```sh
python3 Tools/default_pack.py
python3 Tools/variant_packs.py
python3 Tools/default_pack.py --check
python3 Tools/variant_packs.py --check
python3 .tests/test_naming_sources.py
```

生成器需要 Python 3.11 或更新版本。先生成默认包，其他风格会校验对默认词池的引用。发布时继续使用 `Content/` 和 `Examples/Packages/` 下的包。
