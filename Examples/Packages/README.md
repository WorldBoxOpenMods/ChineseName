# 命名集与词库

安装 `ChineseName.zip` 后，每个世界首次加载时会自动启用随附的包。可在「世界信息 → 命名包」中关闭，状态随世界存档保存。

也可以把额外的 `*.naming.json` 放进该页显示的目录，点击「刷新」后启用。同 ID 的玩家安装包优先于随附的包。命名集可在文化的原版命名学应用，语言词库提供取词用的词条和可分化的词群。

## 命名集

打开文化档案的原版「命名学」，在**命名预设**里选用命名集。如果关闭过随附的包，先在「命名包」页启用命名集和对应的词库。各语言的用词可在语言档案的「词库」页调整。

无文化的普通人类首次需要取名时，从启用的华语、国风、和风及世界地域预设中抽取一套，随亚种存档。同一亚种的无文化成员共享这套初始预设，独立建立文化时沿用它，建文明时最早生成的国家、城市和语言也使用这套风格。已有文化的成员按文化当前的配置取名，在已有居民旁投放时沿用原版继承的文化和语言。子文化继承预设，已生成的名字和姓氏保留。其他命名集可以用 `"humanCultureDefault": true` 加入普通人类的候选，依赖包须同时启用。

| 命名集 | 一起启用的词库 | 姓名、城市与国家示例 |
| --- | --- | --- |
| [国风](guofeng-set.naming.json) | [国风乡土](guofeng-lexicon.naming.json) | 沈怀瑾、槐安府、青云国 |
| [和风](wafuu-set.naming.json) | [和风人地](wafuu-lexicon.naming.json) | 佐藤明美、樱丘城、山城国 |
| [西幻](fantasy-race-set.naming.json) | [西幻诸族](fantasy-race-lexicon.naming.json) | 洛榆薇·绿叶、银柳庭、绿叶王庭 |

西幻按文化起源使用精灵、矮人或兽人的姓名、城塞和部族名。其他文化使用西式译名。国风默认用单姓，可把姓氏词组改成「国风复姓」或同时填两种词库。三套的姓氏都能沿用已有姓氏。

应用后，打开文化档案的原版「命名学」，可以直接改词组、排列和后缀。原版重置按钮恢复当前命名集的默认排列。点语言旗帜可以对照预览，语言的偏好和排除项参与实际取名。已取好的名字保留。

三套也覆盖文化、语言、家族、氏族、战争、联盟、军队、书籍、格言和装备，共 13 类。家族的默认排列沿用创始人姓氏，无姓时从当前语言抽取堂号、姓氏或氏族名。战争默认排列放入进攻国和防守国，联盟放入发起国，军队放入驻地城市。书名随书籍题材取主题词，装备名随实际材质和种类取词。各套用各自的词库组合这些部分。

例如，国风可得「河洛之风」「江渚语」「欧阳一门」「白洲氏族」，和风可得「山城风俗」「山城语」「佐藤家」「武田一门」，西幻可得「银柳传统」「风吟语」「银枝家族」「绿叶氏族」。

三套都可以在词组里填各自的战事、盟约、军号、书名和器物词库，例如「国风战事称谓」「和风盟约称谓」「西幻军号后缀」「国风书名后缀」「和风器物名号」。文化和谱系也可以换用「国风文化词根」「国风语言词根」「国风家族堂号」「和风氏族词根」「矮人语言词根」「兽人语言词根」。

## 世界地域译名

启用[世界地域译名词库](world-styles-lexicon.naming.json)和所需的 `world-*-set.naming.json`。38 套命名集分别可选，共用这一份词库。每套覆盖姓名、城市、国家、文化、语言、家族、氏族、宗教、战争、联盟、军队、书籍、格言和装备。

| 范围 | 可以选择的地域风格 |
| --- | --- |
| 欧洲 | 不列颠、法语、德语、意大利语、古罗马拉丁、希腊、北欧、波兰、俄语、伊比利亚西语、伊比利亚葡语 |
| 西亚与中亚 | 安纳托利亚土耳其语、阿拉伯语、波斯语、蒙古草原、哈萨克草原、乌兹别克绿洲 |
| 东亚、东南亚与南亚 | 朝鲜语、越南语、泰语、马来群岛、爪哇、印度斯坦、孟加拉语、泰米尔 |
| 非洲 | 古埃及、埃塞高原、约鲁巴、斯瓦希里海岸、祖鲁 |
| 美洲 | 北美英语、墨西哥西语、纳瓦特尔、巴西葡语、安第斯克丘亚、拉普拉塔西语 |
| 大洋洲 | 毛利、萨摩亚 |

原文和中文译名保存在同一词条里。不列颠可以生成「约翰·史密斯」，朝鲜语风格按姓在前生成「金敏俊」，蒙古草原、埃塞高原等套装采用单名。地名取材于对应地区，历史地名、现代地名和创作词分组收录。游戏中的国家、制度和礼会名称以这些词条组合，适用于架空世界。

不列颠扩展收录英式姓名，并用聚落和海岸词根构造地名。蒙古草原扩展把蒙古语词素组合成一个完整给名，朝鲜语扩展为每个拟制的双音节名选定一组汉字。这些创作名和译写供游戏使用。内置精灵以林地名为姓，西幻精灵则用音译风格的给名搭配氏族名。

源文件按风格放在 `ChineseNamePackages/` 下，例如 `world/french/`、`species/dwarf/` 和 `guofeng/`。每个风格的 `style.toml` 定义排列和词池，TSV 保存完整词条。共享词池放在 `shared/`。维护方法见仓库内的 `ChineseNamePackages/README.md`。依次运行 `python3 Tools/default_pack.py` 和 `python3 Tools/variant_packs.py` 生成命名包，两个工具都支持 `--check`。

大型地域和物种词库在磁盘上以词群的 `entries` 保存等权词条，每条为 `ID末段=原文=中文`，同文时省略最后一段，词条以 `|` 分隔。请使用 `NamingJson.Read<NamingPack>` 读取，返回的词条、词池和词群与普通命名包结构相同。


地域分组参考[联合国 M49](https://unstats.un.org/unsd/methodology/m49)。部分地名及既有汉译校对过[秘鲁](https://www.mfa.gov.cn/web/gjhdq_676201/gj_676203/nmz_680924/1206_680998/1206x0_681000/)、[埃塞俄比亚](https://www.mfa.gov.cn/web/gjhdq_676201/gj_676203/fz_677316/1206_677366/1206x0_677368/)、[乌兹别克斯坦](https://www.mfa.gov.cn/web/gjhdq_676201/gj_676203/yz_676205/1206_677052/1206x0_677054/)和[萨摩亚](https://www.mfa.gov.cn/web/gjhdq_676201/gj_676203/dyz_681240/1206_681716/1206x0_681718/)的国情资料。

## 游戏物种风格

新世界会自动使用内置物种风格。普通人族用华语姓名和地名，其他受支持的文明依文化起源取词，例如精灵用「银柳王庭」、矮人用「铁脊堡」、灵猫用「猫眼台领」。同一文化的定居者共享排列，具体用词受语言影响。野生个体、派生单位、船只和独立亚种也有对应词库。

在原版命名学为文化选择其他命名预设，或直接编辑排列，即可替换自动风格。可选的[物种风格命名集](species-set.naming.json)还能给普通人族套用「人族」主题词。物种词库已随模组加载，也能直接在其他风格的词组里用。

当前目录记录 35 组风格，包括原版四大文明、开智动物、虫群、糖裔、蒜裔、柑橘、花裔、晶铸、亡灵、菌丝、火脉和星旅等。其余几个分类区分渔船、商船、渡船。比如灵猫可用「夜瞳」「月爪」作个体名，用「猫眼台」「谧檐」作地名词根。独立亚种还可以从出生地的生境取词。

### 北欧排列与灵猫词库

启用「北欧风格」和「世界地域译名词库」，把该猫族文化的基础包设为北欧风格。在它的原版「命名学」中替换以下词组里的文字，保留右侧原有的「作为词库」字形。

| 类别 | 在原版词组填写 | 示例 |
| --- | --- | --- |
| 生物 | 给名填「灵猫个体名」，姓氏填「灵猫地名词根」 | 夜瞳·猫眼台 |
| 城市 | 地名填「灵猫地名词根」 | 猫眼台 |
| 国家 | 国号填「灵猫地名词根」，保留后面的「领」 | 猫眼台领 |

给名在前、姓氏在后，北欧的间隔号和姓氏继承字形照常生效。切换预览语言会从同一灵猫词库按各语言的偏好取词。子语言优先从该文化当前排列会用到的词库中选一项分化，并继承手调权重与排除项。其他文化可以继续用北欧原词组。

要把这套排列用到另一个世界，在文化的「命名学」用旗帜选好导出时使用的语言，再点击「命名包 → 导出」。把导出的文件放入目标游戏的命名包目录，扫描、启用，再将它设为目标文化的基础包。包会携带已改的排列、词组内容、引用的词库、别名和词群。它默认提供语言词库，目标世界可以继续编辑原版命名学与各语言的用词。

## 个人命名预设

在文化命名学展开「命名预设」，点击「保存预设」可保存当前文化的排列和基础词库。个人预设可在同一玩家资料的其他存档中直接选用。应用时，世界保留一份副本，继续使用目标世界的语言偏好和玩家已编辑的命名规则。

在「游戏设置 → 我的预设」可以导出 `*.preset.json`。导出同时将 JSON 复制到剪贴板，并把文件放进玩家资料目录的 `ChineseName/PresetExports`。把 JSON 复制到剪贴板后，点击「导入」并确认即可入库。

每项预设的齿轮菜单可重命名或删除玩家库中的条目。已经应用到存档的副本继续用于取名。

## 自由组合词库

在原版「命名学」的词组中填入表里的词库名，右接「作为词库」。同一词组可以填多个名称，用空格分开。选好词库后，可以用普通词组加后缀，也可以接另一个词库。使用中的词库可以在语言档案的「词库」页调整。

| 词库包 | 适用内容 | 可以直接填进词组的名称 |
| --- | --- | --- |
| [国风乡土](guofeng-lexicon.naming.json) | 古风人名、乡邑、国号、旗号与格言 | 国风单姓、国风复姓、国风双字名、国风名首字、国风名尾字、乡邑地名、国风城邑后缀、国风单字国号、国风双字国号、国风国号后缀、国风格言、国风旗号 |
| [和风人地](wafuu-lexicon.naming.json) | 姓名、地名和社寺 | 和风姓氏、和风给名、和风名首字、和风名尾字、和风地名主体、和风地名后缀、和风国名、和风社寺主体、和风社寺后缀、和风格言、和风书名主体 |
| [西幻诸族](fantasy-race-lexicon.naming.json) | 精灵、矮人和兽人的人名、城市、氏族与文献 | 精灵给名、精灵氏族名、精灵地名主体、精灵地名后缀、精灵语言词根、精灵文献、矮人给名、矮人氏族名、矮人城塞主体、矮人城塞后缀、矮人文献、兽人给名、兽人部族名、兽人地名主体、兽人领地后缀、兽人文献、西幻边地格言 |
| [宗祧编年](lineage-chronicle-lexicon.naming.json) | 堂号、族谱、纪年、封邑与史书 | 宗祧堂号、宗祧堂号后缀、宗族支房称谓、宗族字辈、编年年号、宗祧庙号、宗祧谥号、编年史书主题、编年题名后缀、谱牒后缀、封邑主体、宗祧封爵称谓 |
| [地域译名](real-world-lexicon.naming.json) | 古波斯、古埃及、拉丁、草原、不列颠及中欧 | 古波斯人名、古波斯地名、古波斯称号、古埃及人名、古埃及地名、古埃及称号、拉丁人名、拉丁族名、拉丁地名、草原人名、草原地名、草原国号后缀、不列颠地名、中欧地名 |
| [书志与器物](books-craft-lexicon.naming.json) | 各体裁题名、军号、盟约、器物名号与材料 | 史书题名尾字、博物书题名尾字、兵书题名尾字、学术书题名尾字、故事题名尾字、著述题名尾字、军号主体、军号后缀、盟约主体、盟约后缀、刃器名号、法器名号、甲衣名号、饰物名号、器物金材、器物玉材、器物木骨材 |

例如，把「和风地名主体」接「作为词库」，再接一个只填「城」的词组，可得到「樱丘城」。把「国风复姓」词组接「作为词库」和「沿用已有姓氏」，再加「国风双字名」词组及「作为词库」，则可使用带复姓的完整姓名。两个包一起启用时，同一词组也可以填写「乡邑地名 和风地名主体」。若别的包登记了同名词库，用 `chinesename/wafuu-lexicon.city-root` 这种写法指定来源。

宗祧编年包提供可用于家族名、书名等现有类别的词条。字辈、年号、庙号和谥号在这些排列里是可抽取的文字。

## 贡献者与资料来源

在「世界信息 → 命名包」悬停包状态可看包级署名，也可按署名搜索。在「语言 → 词库」悬停「查看」或词库页的「返回」可看实际参与该词库的包所声明的署名。导出带词库的包或个人预设时会一并保留词库署名。

| 当前内容 | 已核实的贡献与来源 |
| --- | --- |
| 华语地名与人名 | 一米（Inmny）是原作者。现版继续使用旧《百家姓》、真实城名、真实国名和船只名词表，其中保留了 daybreak1929 增补的内容。姓氏的传统资料来自《百家姓》。[旧词表变更](https://github.com/WorldBoxOpenMods/ChineseName/commit/98cf411) |
| 国风乡土 | 选词参考《中文名》1.5.1 国风变体的复姓、特殊姓和双字名，以及《全文明种族版中文名》2.0 的相关姓名和乡邑资料。 |
| 和风人地 | 姓氏、给名和地名参考《中文名（日式）》1.5.1，部分姓氏也可见于《中文名宗法制》2.2。 |
| 西幻诸族 | 精灵、矮人和兽人的姓氏、地名等参考全文明版 2.0 和宗法制 2.2 的种族词表。 |
| 宗祧编年、地域译名、书志与器物 | 宗祧编年的题材参考宗法制 2.2。地域译名参考其中部分古埃及和草原资料。书志与器物参考全文明版 2.0 和宗法制 2.2 的题名与器物词表。 |
| 世界地域译名、物种风格 | 中文名项目整理地域词表、译名和架空称谓，也按游戏内的物种、环境和习性整理词表。地域分组和部分地名汉译的校对资料见上文。[联合国 M49](https://unstats.un.org/unsd/methodology/m49) |
| 命名集、沿革地名、条件排列及附属模组内容 | 当前排列由中文名项目整理。各命名集实际取词时采用其依赖的词库，词库署名单独保留。 |

全文明版 2.0 的清单署名为一米、凸( →_→ )凸、太一、康康。宗法制 2.2 的清单明确列出 Inmny 原作、凸( →_→ )凸扩展，太一和康康维护。两份 1.5.1 压缩包的清单都保留了上游「一米」署名，具体改表者尚无法核实。以上按可核实的版本和角色署名。同一个旧词出现在多个版本时，仅据此无法判断首创者。

半梦半醒在仓库早期扩充了装备和战争命名。daybreak1929 还维护过旧版装备、格言和其他词表。这里记录这两项历史贡献。现版重新整理的相关词表没有逐词作者记录。[半梦半醒的命名扩充](https://github.com/WorldBoxOpenMods/ChineseName/commit/6e0b42f) · [daybreak1929 的格言更新](https://github.com/WorldBoxOpenMods/ChineseName/commit/8d35a97)

旧版压缩包附有 MIT 许可证。发行压缩包保留许可证及此说明。命名包可以用可选的 `credits` 列出包级署名，用 `poolCredits` 按完整词库 ID 补充具体词库的署名。每行可写作者、角色或资料名称。生成包的署名和词表一起维护在 `ChineseNamePackages` 的风格目录中，再用包生成脚本更新 JSON。

### 扩展词表的资料与许可

- 部分人名及中译参考 [Wikidata Names](https://names.toolforge.org/)（Sascha Brawer，CC0）和 [Faker](https://github.com/joke2k/faker) 40.83.0 的本地化姓名表。其他词条包括按各套风格拟制的复合名、音译和意译。
- 部分聚落名和别名来自 [GeoNames](https://www.geonames.org/export/)（CC BY），通过 [geonamescache](https://github.com/yaph/geonamescache) 3.0.2 筛选，并做了简体转换、转写、缩略和组合。地名与架空名称混用，政权和行政区划均为游戏设定。

#### Faker

```text
Copyright (c) 2012 Daniele Faraglia

Permission is hereby granted, free of charge, to any person obtaining a copy
of this software and associated documentation files (the "Software"), to deal
in the Software without restriction, including without limitation the rights
to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
copies of the Software, and to permit persons to whom the Software is
furnished to do so, subject to the following conditions:

The above copyright notice and this permission notice shall be included in
all copies or substantial portions of the Software.

THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN
THE SOFTWARE.
```

#### geonamescache

```text
Copyright (C) 2021 by Ramiro Gómez (https://ramiro.org/)

Permission is hereby granted, free of charge, to any person obtaining a copy of
this software and associated documentation files (the "Software"), to deal in
the Software without restriction, including without limitation the rights to
use, copy, modify, merge, publish, distribute, sublicense, and/or sell copies of
the Software, and to permit persons to whom the Software is furnished to do so,
subject to the following conditions:

The above copyright notice and this permission notice shall be included in all
copies or substantial portions of the Software.

THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY, FITNESS
FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE AUTHORS OR
COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER LIABILITY, WHETHER
IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM, OUT OF OR IN
CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE SOFTWARE.
```
