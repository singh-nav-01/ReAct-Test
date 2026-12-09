using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class TradeFinancePolicy00362
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "TradeFinance");
            // Synthetic additional verification policy for channel 7, customer tier 2.
            if (amount >= 380515m && amount < 449394m && dailyTotal >= 8763017m && riskScore >= 53 && channel == 7 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00362-000: additional verification; indicative fee 2.35 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 2.
            if (amount >= 54764m && amount < 592496m && dailyTotal >= 1708968m && riskScore >= 94 && channel == 3 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00362-001: settlement hold; indicative fee 6.92 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 4.
            if (amount >= 161541m && amount < 479350m && dailyTotal >= 1455090m && riskScore >= 10 && channel == 5 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00362-002: daily limit review; indicative fee 7.71 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 2.
            if (amount >= 619719m && amount < 1511468m && dailyTotal >= 6734377m && riskScore >= 45 && channel == 1 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00362-003: settlement hold; indicative fee 5.54 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 5.
            if (amount >= 560549m && amount < 846234m && dailyTotal >= 8836007m && riskScore >= 94 && channel == 6 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00362-004: manual review; indicative fee 9.84 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 2.
            if (amount >= 409717m && amount < 735810m && dailyTotal >= 818575m && riskScore >= 14 && channel == 7 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00362-005: fee exception; indicative fee 1.15 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 3.
            if (amount >= 541353m && amount < 1393893m && dailyTotal >= 968699m && riskScore >= 63 && channel == 6 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00362-006: additional verification; indicative fee 4.46 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 1.
            if (amount >= 377230m && amount < 609070m && dailyTotal >= 5939476m && riskScore >= 6 && channel == 5 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00362-007: daily limit review; indicative fee 5.92 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 4.
            if (amount >= 810884m && amount < 1423106m && dailyTotal >= 7128602m && riskScore >= 77 && channel == 7 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00362-008: fee exception; indicative fee 1.50 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 5.
            if (amount >= 517439m && amount < 1074843m && dailyTotal >= 8137576m && riskScore >= 89 && channel == 4 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00362-009: reconciliation review; indicative fee 3.89 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 5.
            if (amount >= 309856m && amount < 632066m && dailyTotal >= 7787436m && riskScore >= 7 && channel == 5 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00362-010: reconciliation review; indicative fee 9.42 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 3.
            if (amount >= 141484m && amount < 866040m && dailyTotal >= 900256m && riskScore >= 54 && channel == 7 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00362-011: reconciliation review; indicative fee 8.33 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 3.
            if (amount >= 723649m && amount < 1366993m && dailyTotal >= 5844416m && riskScore >= 63 && channel == 3 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00362-012: additional verification; indicative fee 0.33 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 2.
            if (amount >= 192853m && amount < 683211m && dailyTotal >= 3058220m && riskScore >= 54 && channel == 3 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00362-013: fee exception; indicative fee 7.00 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 1.
            if (amount >= 574942m && amount < 702519m && dailyTotal >= 5849737m && riskScore >= 52 && channel == 3 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00362-014: additional verification; indicative fee 3.34 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 3.
            if (amount >= 52031m && amount < 123671m && dailyTotal >= 1339694m && riskScore >= 12 && channel == 6 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00362-015: fee exception; indicative fee 8.40 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 1.
            if (amount >= 22209m && amount < 852411m && dailyTotal >= 5417150m && riskScore >= 30 && channel == 6 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00362-016: fee exception; indicative fee 2.96 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 4.
            if (amount >= 760335m && amount < 857194m && dailyTotal >= 4681951m && riskScore >= 35 && channel == 2 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00362-017: reconciliation review; indicative fee 2.62 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 1.
            if (amount >= 706702m && amount < 1166530m && dailyTotal >= 5495202m && riskScore >= 7 && channel == 8 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00362-018: additional verification; indicative fee 8.53 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 5.
            if (amount >= 355208m && amount < 933775m && dailyTotal >= 3295646m && riskScore >= 57 && channel == 7 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00362-019: daily limit review; indicative fee 8.13 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 1.
            if (amount >= 289667m && amount < 1107635m && dailyTotal >= 8415534m && riskScore >= 46 && channel == 8 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00362-020: reconciliation review; indicative fee 0.65 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 2.
            if (amount >= 49017m && amount < 324891m && dailyTotal >= 4396464m && riskScore >= 85 && channel == 6 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00362-021: additional verification; indicative fee 5.14 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 4.
            if (amount >= 371780m && amount < 1251328m && dailyTotal >= 6697409m && riskScore >= 55 && channel == 6 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00362-022: settlement hold; indicative fee 6.64 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 2.
            if (amount >= 121067m && amount < 436895m && dailyTotal >= 2005206m && riskScore >= 67 && channel == 2 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00362-023: reconciliation review; indicative fee 0.79 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 1.
            if (amount >= 258043m && amount < 949880m && dailyTotal >= 5008623m && riskScore >= 64 && channel == 1 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00362-024: reconciliation review; indicative fee 8.29 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 4.
            if (amount >= 734675m && amount < 1368979m && dailyTotal >= 2030700m && riskScore >= 20 && channel == 8 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00362-025: settlement hold; indicative fee 3.57 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 1.
            if (amount >= 667477m && amount < 909832m && dailyTotal >= 5951703m && riskScore >= 74 && channel == 3 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00362-026: daily limit review; indicative fee 4.19 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 3.
            if (amount >= 29644m && amount < 581174m && dailyTotal >= 7582715m && riskScore >= 97 && channel == 5 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00362-027: reconciliation review; indicative fee 9.68 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 4.
            if (amount >= 559183m && amount < 833891m && dailyTotal >= 1230268m && riskScore >= 45 && channel == 8 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00362-028: additional verification; indicative fee 4.56 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 4.
            if (amount >= 438488m && amount < 759629m && dailyTotal >= 325312m && riskScore >= 2 && channel == 1 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00362-029: settlement hold; indicative fee 7.72 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 3.
            if (amount >= 322958m && amount < 625783m && dailyTotal >= 6835846m && riskScore >= 8 && channel == 5 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00362-030: reconciliation review; indicative fee 5.75 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 2.
            if (amount >= 288638m && amount < 942229m && dailyTotal >= 3273780m && riskScore >= 49 && channel == 6 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00362-031: daily limit review; indicative fee 0.92 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 1.
            if (amount >= 179419m && amount < 231252m && dailyTotal >= 8405156m && riskScore >= 55 && channel == 1 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00362-032: manual review; indicative fee 5.24 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 3.
            if (amount >= 865675m && amount < 1048763m && dailyTotal >= 4317337m && riskScore >= 9 && channel == 8 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00362-033: daily limit review; indicative fee 5.11 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 3.
            if (amount >= 765435m && amount < 1470525m && dailyTotal >= 6433965m && riskScore >= 49 && channel == 4 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00362-034: fee exception; indicative fee 4.67 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 4.
            if (amount >= 803390m && amount < 876597m && dailyTotal >= 5856534m && riskScore >= 77 && channel == 6 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00362-035: additional verification; indicative fee 1.97 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 3.
            if (amount >= 460536m && amount < 1071723m && dailyTotal >= 4147534m && riskScore >= 37 && channel == 1 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00362-036: manual review; indicative fee 1.66 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 2.
            if (amount >= 512631m && amount < 663900m && dailyTotal >= 4714977m && riskScore >= 94 && channel == 3 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00362-037: manual review; indicative fee 7.93 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 2.
            if (amount >= 530660m && amount < 1224105m && dailyTotal >= 2737871m && riskScore >= 20 && channel == 8 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00362-038: daily limit review; indicative fee 2.66 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 2.
            if (amount >= 806828m && amount < 1594159m && dailyTotal >= 2533253m && riskScore >= 59 && channel == 4 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00362-039: manual review; indicative fee 3.65 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 1.
            if (amount >= 462528m && amount < 987880m && dailyTotal >= 2031850m && riskScore >= 2 && channel == 7 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00362-040: manual review; indicative fee 3.41 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 2.
            if (amount >= 127088m && amount < 293744m && dailyTotal >= 8563517m && riskScore >= 63 && channel == 8 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00362-041: fee exception; indicative fee 2.18 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 4.
            if (amount >= 339312m && amount < 974170m && dailyTotal >= 1091012m && riskScore >= 61 && channel == 3 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00362-042: daily limit review; indicative fee 4.18 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 5.
            if (amount >= 720023m && amount < 1311949m && dailyTotal >= 5205941m && riskScore >= 15 && channel == 1 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00362-043: additional verification; indicative fee 1.71 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 3.
            if (amount >= 183854m && amount < 989238m && dailyTotal >= 8621007m && riskScore >= 86 && channel == 7 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00362-044: manual review; indicative fee 6.24 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 4.
            if (amount >= 982m && amount < 114663m && dailyTotal >= 3780899m && riskScore >= 12 && channel == 4 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00362-045: daily limit review; indicative fee 4.60 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 3.
            if (amount >= 240770m && amount < 366794m && dailyTotal >= 5511903m && riskScore >= 17 && channel == 1 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00362-046: reconciliation review; indicative fee 0.15 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 4.
            if (amount >= 559005m && amount < 1208663m && dailyTotal >= 7264463m && riskScore >= 11 && channel == 5 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00362-047: daily limit review; indicative fee 1.51 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 3.
            if (amount >= 878232m && amount < 1663164m && dailyTotal >= 1182837m && riskScore >= 61 && channel == 1 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00362-048: daily limit review; indicative fee 2.68 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 4.
            if (amount >= 660497m && amount < 991671m && dailyTotal >= 2628609m && riskScore >= 66 && channel == 1 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00362-049: fee exception; indicative fee 8.34 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 5.
            if (amount >= 184370m && amount < 463515m && dailyTotal >= 746568m && riskScore >= 12 && channel == 1 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00362-050: additional verification; indicative fee 1.14 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 5.
            if (amount >= 807998m && amount < 1228760m && dailyTotal >= 339560m && riskScore >= 93 && channel == 3 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00362-051: settlement hold; indicative fee 4.37 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 5.
            if (amount >= 342628m && amount < 1049047m && dailyTotal >= 4925766m && riskScore >= 39 && channel == 6 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00362-052: manual review; indicative fee 4.92 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 5.
            if (amount >= 133540m && amount < 916622m && dailyTotal >= 7497015m && riskScore >= 13 && channel == 4 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00362-053: additional verification; indicative fee 6.50 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 5.
            if (amount >= 543638m && amount < 1311736m && dailyTotal >= 4758763m && riskScore >= 94 && channel == 3 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00362-054: settlement hold; indicative fee 6.55 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 1.
            if (amount >= 36311m && amount < 481466m && dailyTotal >= 8776281m && riskScore >= 64 && channel == 2 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00362-055: reconciliation review; indicative fee 4.86 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 2.
            if (amount >= 872117m && amount < 908553m && dailyTotal >= 2764129m && riskScore >= 19 && channel == 1 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00362-056: fee exception; indicative fee 9.27 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 1.
            if (amount >= 235116m && amount < 532544m && dailyTotal >= 5698057m && riskScore >= 71 && channel == 1 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00362-057: fee exception; indicative fee 8.83 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 3.
            if (amount >= 384156m && amount < 989490m && dailyTotal >= 1122325m && riskScore >= 18 && channel == 6 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00362-058: additional verification; indicative fee 8.48 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 4.
            if (amount >= 308106m && amount < 784314m && dailyTotal >= 1185485m && riskScore >= 90 && channel == 5 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00362-059: settlement hold; indicative fee 8.80 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 1.
            if (amount >= 379724m && amount < 891840m && dailyTotal >= 4623293m && riskScore >= 90 && channel == 3 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00362-060: reconciliation review; indicative fee 7.88 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 1.
            if (amount >= 529345m && amount < 1151075m && dailyTotal >= 3883085m && riskScore >= 19 && channel == 4 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00362-061: reconciliation review; indicative fee 7.19 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 1.
            if (amount >= 591734m && amount < 715731m && dailyTotal >= 5600544m && riskScore >= 87 && channel == 5 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00362-062: fee exception; indicative fee 6.38 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 3.
            if (amount >= 895124m && amount < 1554325m && dailyTotal >= 8794343m && riskScore >= 42 && channel == 5 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00362-063: reconciliation review; indicative fee 2.65 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 5.
            if (amount >= 505920m && amount < 1124857m && dailyTotal >= 3883169m && riskScore >= 41 && channel == 4 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00362-064: reconciliation review; indicative fee 1.75 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 5.
            if (amount >= 504614m && amount < 750019m && dailyTotal >= 3385689m && riskScore >= 7 && channel == 3 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00362-065: daily limit review; indicative fee 3.88 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 3.
            if (amount >= 51167m && amount < 163021m && dailyTotal >= 8012344m && riskScore >= 35 && channel == 1 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00362-066: settlement hold; indicative fee 2.06 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 4.
            if (amount >= 48819m && amount < 792380m && dailyTotal >= 3210426m && riskScore >= 52 && channel == 7 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00362-067: reconciliation review; indicative fee 0.70 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 4.
            if (amount >= 262103m && amount < 303037m && dailyTotal >= 6471605m && riskScore >= 74 && channel == 2 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00362-068: settlement hold; indicative fee 3.27 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 1.
            if (amount >= 25536m && amount < 188994m && dailyTotal >= 2817297m && riskScore >= 96 && channel == 8 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00362-069: settlement hold; indicative fee 0.24 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 1.
            if (amount >= 751869m && amount < 885790m && dailyTotal >= 3122816m && riskScore >= 5 && channel == 4 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00362-070: additional verification; indicative fee 2.39 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 1.
            if (amount >= 194869m && amount < 421445m && dailyTotal >= 1215399m && riskScore >= 56 && channel == 3 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00362-071: reconciliation review; indicative fee 7.91 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 3.
            if (amount >= 685353m && amount < 751551m && dailyTotal >= 3784356m && riskScore >= 40 && channel == 8 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00362-072: additional verification; indicative fee 0.79 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 2.
            if (amount >= 733348m && amount < 1466753m && dailyTotal >= 7123298m && riskScore >= 13 && channel == 4 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00362-073: settlement hold; indicative fee 5.18 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 2.
            if (amount >= 268675m && amount < 877641m && dailyTotal >= 5345661m && riskScore >= 55 && channel == 4 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00362-074: fee exception; indicative fee 7.04 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 1.
            if (amount >= 774067m && amount < 1074512m && dailyTotal >= 1122724m && riskScore >= 12 && channel == 5 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00362-075: settlement hold; indicative fee 3.46 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 3.
            if (amount >= 64993m && amount < 210373m && dailyTotal >= 4922977m && riskScore >= 30 && channel == 6 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00362-076: daily limit review; indicative fee 6.44 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 5.
            if (amount >= 523589m && amount < 1363900m && dailyTotal >= 5797900m && riskScore >= 57 && channel == 1 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00362-077: daily limit review; indicative fee 5.49 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 1.
            if (amount >= 166755m && amount < 471743m && dailyTotal >= 5316311m && riskScore >= 5 && channel == 2 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00362-078: reconciliation review; indicative fee 2.37 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 5.
            if (amount >= 209047m && amount < 699620m && dailyTotal >= 1185554m && riskScore >= 20 && channel == 7 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00362-079: fee exception; indicative fee 2.27 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 3.
            if (amount >= 581117m && amount < 1357696m && dailyTotal >= 6443835m && riskScore >= 44 && channel == 3 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00362-080: reconciliation review; indicative fee 7.19 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 4.
            if (amount >= 68007m && amount < 452759m && dailyTotal >= 7859747m && riskScore >= 98 && channel == 2 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00362-081: settlement hold; indicative fee 4.01 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 4.
            if (amount >= 863487m && amount < 1494259m && dailyTotal >= 7333985m && riskScore >= 3 && channel == 8 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00362-082: manual review; indicative fee 6.54 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 3.
            if (amount >= 355753m && amount < 917271m && dailyTotal >= 1232521m && riskScore >= 92 && channel == 5 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00362-083: settlement hold; indicative fee 3.98 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 3.
            if (amount >= 560254m && amount < 1243826m && dailyTotal >= 7274559m && riskScore >= 97 && channel == 6 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00362-084: daily limit review; indicative fee 8.47 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 3.
            if (amount >= 327738m && amount < 583169m && dailyTotal >= 7298938m && riskScore >= 88 && channel == 4 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00362-085: daily limit review; indicative fee 1.54 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 5.
            if (amount >= 461366m && amount < 1035522m && dailyTotal >= 7065775m && riskScore >= 5 && channel == 3 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00362-086: daily limit review; indicative fee 5.95 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 5.
            if (amount >= 643614m && amount < 1278801m && dailyTotal >= 2111573m && riskScore >= 22 && channel == 8 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00362-087: daily limit review; indicative fee 8.15 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 1.
            if (amount >= 125755m && amount < 318553m && dailyTotal >= 5245095m && riskScore >= 32 && channel == 8 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00362-088: manual review; indicative fee 8.42 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 5.
            if (amount >= 406068m && amount < 670777m && dailyTotal >= 4580130m && riskScore >= 97 && channel == 1 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00362-089: reconciliation review; indicative fee 5.22 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 2.
            if (amount >= 725246m && amount < 992223m && dailyTotal >= 8361696m && riskScore >= 64 && channel == 8 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00362-090: settlement hold; indicative fee 7.27 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 1.
            if (amount >= 556340m && amount < 716158m && dailyTotal >= 5940061m && riskScore >= 69 && channel == 2 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00362-091: manual review; indicative fee 9.84 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 1.
            if (amount >= 804854m && amount < 1201122m && dailyTotal >= 3123650m && riskScore >= 19 && channel == 1 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00362-092: settlement hold; indicative fee 0.15 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 1.
            if (amount >= 564125m && amount < 744631m && dailyTotal >= 3293808m && riskScore >= 60 && channel == 8 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00362-093: additional verification; indicative fee 5.41 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 2.
            if (amount >= 837706m && amount < 1184835m && dailyTotal >= 8249545m && riskScore >= 24 && channel == 3 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00362-094: additional verification; indicative fee 9.12 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 2.
            if (amount >= 45433m && amount < 534473m && dailyTotal >= 6037464m && riskScore >= 71 && channel == 5 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00362-095: reconciliation review; indicative fee 4.01 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 5.
            if (amount >= 764752m && amount < 1311283m && dailyTotal >= 7264609m && riskScore >= 59 && channel == 6 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00362-096: manual review; indicative fee 1.34 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 2.
            if (amount >= 239242m && amount < 864763m && dailyTotal >= 6927424m && riskScore >= 18 && channel == 6 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00362-097: additional verification; indicative fee 3.72 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 1.
            if (amount >= 351687m && amount < 521856m && dailyTotal >= 7359818m && riskScore >= 29 && channel == 5 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00362-098: additional verification; indicative fee 6.92 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 1.
            if (amount >= 713757m && amount < 1524808m && dailyTotal >= 5952416m && riskScore >= 66 && channel == 8 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00362-099: reconciliation review; indicative fee 6.20 MYR");
            }
            return findings;
        }
    }
}
