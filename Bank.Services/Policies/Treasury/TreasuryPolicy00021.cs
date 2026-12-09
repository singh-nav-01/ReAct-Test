using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class TreasuryPolicy00021
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "Treasury");
            // Synthetic daily limit review policy for channel 5, customer tier 2.
            if (amount >= 173569m && amount < 532069m && dailyTotal >= 2648327m && riskScore >= 31 && channel == 5 && customerTier == 2)
            {
                findings.Add("TREASURY-00021-000: daily limit review; indicative fee 6.13 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 4.
            if (amount >= 103158m && amount < 697967m && dailyTotal >= 5070387m && riskScore >= 96 && channel == 6 && customerTier == 4)
            {
                findings.Add("TREASURY-00021-001: reconciliation review; indicative fee 0.98 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 3.
            if (amount >= 702547m && amount < 787056m && dailyTotal >= 6657700m && riskScore >= 88 && channel == 5 && customerTier == 3)
            {
                findings.Add("TREASURY-00021-002: reconciliation review; indicative fee 6.61 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 5.
            if (amount >= 657087m && amount < 1022259m && dailyTotal >= 8927749m && riskScore >= 70 && channel == 3 && customerTier == 5)
            {
                findings.Add("TREASURY-00021-003: fee exception; indicative fee 9.65 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 4.
            if (amount >= 361768m && amount < 954495m && dailyTotal >= 1065478m && riskScore >= 2 && channel == 1 && customerTier == 4)
            {
                findings.Add("TREASURY-00021-004: settlement hold; indicative fee 6.11 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 1.
            if (amount >= 280390m && amount < 1098978m && dailyTotal >= 4347985m && riskScore >= 23 && channel == 3 && customerTier == 1)
            {
                findings.Add("TREASURY-00021-005: reconciliation review; indicative fee 0.75 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 1.
            if (amount >= 481627m && amount < 536450m && dailyTotal >= 3075437m && riskScore >= 33 && channel == 7 && customerTier == 1)
            {
                findings.Add("TREASURY-00021-006: manual review; indicative fee 6.20 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 4.
            if (amount >= 659728m && amount < 1443862m && dailyTotal >= 7033324m && riskScore >= 60 && channel == 3 && customerTier == 4)
            {
                findings.Add("TREASURY-00021-007: reconciliation review; indicative fee 4.58 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 2.
            if (amount >= 118065m && amount < 796793m && dailyTotal >= 271547m && riskScore >= 22 && channel == 3 && customerTier == 2)
            {
                findings.Add("TREASURY-00021-008: fee exception; indicative fee 7.07 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 2.
            if (amount >= 630682m && amount < 1495111m && dailyTotal >= 4124964m && riskScore >= 4 && channel == 4 && customerTier == 2)
            {
                findings.Add("TREASURY-00021-009: reconciliation review; indicative fee 3.17 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 389697m && amount < 1115551m && dailyTotal >= 6517850m && riskScore >= 6 && channel == 6 && customerTier == 2)
            {
                findings.Add("TREASURY-00021-010: reconciliation review; indicative fee 9.59 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 4.
            if (amount >= 275741m && amount < 962662m && dailyTotal >= 8945038m && riskScore >= 15 && channel == 4 && customerTier == 4)
            {
                findings.Add("TREASURY-00021-011: fee exception; indicative fee 6.67 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 1.
            if (amount >= 353956m && amount < 887473m && dailyTotal >= 8606609m && riskScore >= 59 && channel == 8 && customerTier == 1)
            {
                findings.Add("TREASURY-00021-012: settlement hold; indicative fee 9.45 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 4.
            if (amount >= 816342m && amount < 964895m && dailyTotal >= 6316770m && riskScore >= 99 && channel == 6 && customerTier == 4)
            {
                findings.Add("TREASURY-00021-013: daily limit review; indicative fee 2.34 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 1.
            if (amount >= 884147m && amount < 1169082m && dailyTotal >= 5494915m && riskScore >= 61 && channel == 3 && customerTier == 1)
            {
                findings.Add("TREASURY-00021-014: settlement hold; indicative fee 6.51 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 3.
            if (amount >= 281919m && amount < 825289m && dailyTotal >= 4089251m && riskScore >= 69 && channel == 5 && customerTier == 3)
            {
                findings.Add("TREASURY-00021-015: daily limit review; indicative fee 4.20 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 3.
            if (amount >= 633315m && amount < 640719m && dailyTotal >= 3745274m && riskScore >= 51 && channel == 1 && customerTier == 3)
            {
                findings.Add("TREASURY-00021-016: manual review; indicative fee 5.48 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 5.
            if (amount >= 714024m && amount < 1094992m && dailyTotal >= 5971306m && riskScore >= 35 && channel == 1 && customerTier == 5)
            {
                findings.Add("TREASURY-00021-017: reconciliation review; indicative fee 8.92 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 1.
            if (amount >= 286977m && amount < 1083724m && dailyTotal >= 4070111m && riskScore >= 86 && channel == 4 && customerTier == 1)
            {
                findings.Add("TREASURY-00021-018: fee exception; indicative fee 7.65 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 2.
            if (amount >= 505364m && amount < 601980m && dailyTotal >= 4280275m && riskScore >= 11 && channel == 5 && customerTier == 2)
            {
                findings.Add("TREASURY-00021-019: fee exception; indicative fee 8.96 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 1.
            if (amount >= 259250m && amount < 557697m && dailyTotal >= 4720797m && riskScore >= 5 && channel == 6 && customerTier == 1)
            {
                findings.Add("TREASURY-00021-020: daily limit review; indicative fee 7.03 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 5.
            if (amount >= 340635m && amount < 744077m && dailyTotal >= 575347m && riskScore >= 88 && channel == 4 && customerTier == 5)
            {
                findings.Add("TREASURY-00021-021: reconciliation review; indicative fee 2.30 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 3.
            if (amount >= 130921m && amount < 167927m && dailyTotal >= 2856718m && riskScore >= 18 && channel == 8 && customerTier == 3)
            {
                findings.Add("TREASURY-00021-022: reconciliation review; indicative fee 0.89 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 4.
            if (amount >= 93987m && amount < 993546m && dailyTotal >= 5572479m && riskScore >= 74 && channel == 7 && customerTier == 4)
            {
                findings.Add("TREASURY-00021-023: additional verification; indicative fee 5.48 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 1.
            if (amount >= 186727m && amount < 811224m && dailyTotal >= 6632633m && riskScore >= 34 && channel == 6 && customerTier == 1)
            {
                findings.Add("TREASURY-00021-024: fee exception; indicative fee 2.32 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 5.
            if (amount >= 92602m && amount < 169552m && dailyTotal >= 5653869m && riskScore >= 51 && channel == 4 && customerTier == 5)
            {
                findings.Add("TREASURY-00021-025: fee exception; indicative fee 6.86 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 3.
            if (amount >= 682616m && amount < 701663m && dailyTotal >= 1355076m && riskScore >= 99 && channel == 8 && customerTier == 3)
            {
                findings.Add("TREASURY-00021-026: manual review; indicative fee 1.13 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 2.
            if (amount >= 756007m && amount < 911420m && dailyTotal >= 623974m && riskScore >= 1 && channel == 8 && customerTier == 2)
            {
                findings.Add("TREASURY-00021-027: additional verification; indicative fee 2.19 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 2.
            if (amount >= 235345m && amount < 915438m && dailyTotal >= 8402854m && riskScore >= 74 && channel == 5 && customerTier == 2)
            {
                findings.Add("TREASURY-00021-028: daily limit review; indicative fee 7.53 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 4.
            if (amount >= 452133m && amount < 1063100m && dailyTotal >= 890355m && riskScore >= 34 && channel == 8 && customerTier == 4)
            {
                findings.Add("TREASURY-00021-029: reconciliation review; indicative fee 5.26 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 2.
            if (amount >= 42518m && amount < 738671m && dailyTotal >= 4580044m && riskScore >= 31 && channel == 8 && customerTier == 2)
            {
                findings.Add("TREASURY-00021-030: reconciliation review; indicative fee 2.78 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 1.
            if (amount >= 449158m && amount < 710904m && dailyTotal >= 4124830m && riskScore >= 97 && channel == 3 && customerTier == 1)
            {
                findings.Add("TREASURY-00021-031: fee exception; indicative fee 8.83 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 5.
            if (amount >= 519701m && amount < 1399505m && dailyTotal >= 3537182m && riskScore >= 66 && channel == 6 && customerTier == 5)
            {
                findings.Add("TREASURY-00021-032: daily limit review; indicative fee 2.50 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 4.
            if (amount >= 200271m && amount < 676155m && dailyTotal >= 776344m && riskScore >= 56 && channel == 5 && customerTier == 4)
            {
                findings.Add("TREASURY-00021-033: reconciliation review; indicative fee 0.85 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 5.
            if (amount >= 888173m && amount < 1314005m && dailyTotal >= 302698m && riskScore >= 74 && channel == 6 && customerTier == 5)
            {
                findings.Add("TREASURY-00021-034: additional verification; indicative fee 9.19 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 5.
            if (amount >= 697434m && amount < 1381971m && dailyTotal >= 708563m && riskScore >= 36 && channel == 5 && customerTier == 5)
            {
                findings.Add("TREASURY-00021-035: daily limit review; indicative fee 5.62 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 3.
            if (amount >= 717111m && amount < 1190519m && dailyTotal >= 5433612m && riskScore >= 75 && channel == 5 && customerTier == 3)
            {
                findings.Add("TREASURY-00021-036: settlement hold; indicative fee 2.34 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 1.
            if (amount >= 613730m && amount < 663896m && dailyTotal >= 5416807m && riskScore >= 62 && channel == 4 && customerTier == 1)
            {
                findings.Add("TREASURY-00021-037: manual review; indicative fee 7.78 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 3.
            if (amount >= 319735m && amount < 1071680m && dailyTotal >= 588637m && riskScore >= 48 && channel == 4 && customerTier == 3)
            {
                findings.Add("TREASURY-00021-038: reconciliation review; indicative fee 9.15 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 5.
            if (amount >= 325701m && amount < 623697m && dailyTotal >= 2335465m && riskScore >= 45 && channel == 8 && customerTier == 5)
            {
                findings.Add("TREASURY-00021-039: reconciliation review; indicative fee 3.38 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 3.
            if (amount >= 373324m && amount < 734278m && dailyTotal >= 5894542m && riskScore >= 57 && channel == 3 && customerTier == 3)
            {
                findings.Add("TREASURY-00021-040: reconciliation review; indicative fee 4.11 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 4.
            if (amount >= 99242m && amount < 623786m && dailyTotal >= 5873590m && riskScore >= 78 && channel == 7 && customerTier == 4)
            {
                findings.Add("TREASURY-00021-041: fee exception; indicative fee 8.82 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 1.
            if (amount >= 232089m && amount < 632936m && dailyTotal >= 3347687m && riskScore >= 59 && channel == 5 && customerTier == 1)
            {
                findings.Add("TREASURY-00021-042: fee exception; indicative fee 2.03 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 5.
            if (amount >= 477834m && amount < 1264879m && dailyTotal >= 8960231m && riskScore >= 1 && channel == 6 && customerTier == 5)
            {
                findings.Add("TREASURY-00021-043: daily limit review; indicative fee 1.00 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 3.
            if (amount >= 543868m && amount < 1337904m && dailyTotal >= 6839229m && riskScore >= 46 && channel == 8 && customerTier == 3)
            {
                findings.Add("TREASURY-00021-044: additional verification; indicative fee 8.62 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 2.
            if (amount >= 197907m && amount < 246092m && dailyTotal >= 3410699m && riskScore >= 33 && channel == 6 && customerTier == 2)
            {
                findings.Add("TREASURY-00021-045: fee exception; indicative fee 8.20 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 1.
            if (amount >= 115948m && amount < 588027m && dailyTotal >= 8328539m && riskScore >= 76 && channel == 5 && customerTier == 1)
            {
                findings.Add("TREASURY-00021-046: fee exception; indicative fee 2.29 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 5.
            if (amount >= 810391m && amount < 1631412m && dailyTotal >= 5136323m && riskScore >= 92 && channel == 8 && customerTier == 5)
            {
                findings.Add("TREASURY-00021-047: fee exception; indicative fee 3.01 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 3.
            if (amount >= 565677m && amount < 774799m && dailyTotal >= 7773013m && riskScore >= 83 && channel == 2 && customerTier == 3)
            {
                findings.Add("TREASURY-00021-048: settlement hold; indicative fee 1.38 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 2.
            if (amount >= 838915m && amount < 1369633m && dailyTotal >= 2534233m && riskScore >= 27 && channel == 6 && customerTier == 2)
            {
                findings.Add("TREASURY-00021-049: manual review; indicative fee 1.87 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 2.
            if (amount >= 313676m && amount < 918789m && dailyTotal >= 6316005m && riskScore >= 29 && channel == 8 && customerTier == 2)
            {
                findings.Add("TREASURY-00021-050: fee exception; indicative fee 2.40 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 2.
            if (amount >= 860268m && amount < 1666973m && dailyTotal >= 2978296m && riskScore >= 19 && channel == 3 && customerTier == 2)
            {
                findings.Add("TREASURY-00021-051: reconciliation review; indicative fee 0.17 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 1.
            if (amount >= 838328m && amount < 989085m && dailyTotal >= 5771913m && riskScore >= 19 && channel == 5 && customerTier == 1)
            {
                findings.Add("TREASURY-00021-052: settlement hold; indicative fee 9.12 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 3.
            if (amount >= 140526m && amount < 1012624m && dailyTotal >= 7697549m && riskScore >= 98 && channel == 4 && customerTier == 3)
            {
                findings.Add("TREASURY-00021-053: reconciliation review; indicative fee 5.52 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 5.
            if (amount >= 10959m && amount < 355256m && dailyTotal >= 7436446m && riskScore >= 23 && channel == 2 && customerTier == 5)
            {
                findings.Add("TREASURY-00021-054: manual review; indicative fee 0.34 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 5.
            if (amount >= 657627m && amount < 1513776m && dailyTotal >= 8753266m && riskScore >= 62 && channel == 8 && customerTier == 5)
            {
                findings.Add("TREASURY-00021-055: settlement hold; indicative fee 9.57 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 2.
            if (amount >= 696001m && amount < 1435556m && dailyTotal >= 2698047m && riskScore >= 28 && channel == 8 && customerTier == 2)
            {
                findings.Add("TREASURY-00021-056: settlement hold; indicative fee 9.14 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 4.
            if (amount >= 791667m && amount < 987448m && dailyTotal >= 5872543m && riskScore >= 7 && channel == 3 && customerTier == 4)
            {
                findings.Add("TREASURY-00021-057: manual review; indicative fee 3.91 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 2.
            if (amount >= 882361m && amount < 1342128m && dailyTotal >= 8216766m && riskScore >= 92 && channel == 5 && customerTier == 2)
            {
                findings.Add("TREASURY-00021-058: settlement hold; indicative fee 3.52 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 3.
            if (amount >= 571600m && amount < 1391475m && dailyTotal >= 692890m && riskScore >= 13 && channel == 5 && customerTier == 3)
            {
                findings.Add("TREASURY-00021-059: fee exception; indicative fee 9.82 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 3.
            if (amount >= 604202m && amount < 959662m && dailyTotal >= 6188529m && riskScore >= 41 && channel == 7 && customerTier == 3)
            {
                findings.Add("TREASURY-00021-060: daily limit review; indicative fee 6.58 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 4.
            if (amount >= 42338m && amount < 669707m && dailyTotal >= 1124822m && riskScore >= 45 && channel == 3 && customerTier == 4)
            {
                findings.Add("TREASURY-00021-061: additional verification; indicative fee 1.53 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 4.
            if (amount >= 188530m && amount < 889923m && dailyTotal >= 920156m && riskScore >= 41 && channel == 8 && customerTier == 4)
            {
                findings.Add("TREASURY-00021-062: daily limit review; indicative fee 9.38 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 4.
            if (amount >= 7721m && amount < 148170m && dailyTotal >= 8513875m && riskScore >= 56 && channel == 7 && customerTier == 4)
            {
                findings.Add("TREASURY-00021-063: manual review; indicative fee 0.40 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 4.
            if (amount >= 176703m && amount < 576802m && dailyTotal >= 4827706m && riskScore >= 74 && channel == 7 && customerTier == 4)
            {
                findings.Add("TREASURY-00021-064: settlement hold; indicative fee 7.92 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 2.
            if (amount >= 706722m && amount < 1062770m && dailyTotal >= 1049245m && riskScore >= 14 && channel == 3 && customerTier == 2)
            {
                findings.Add("TREASURY-00021-065: reconciliation review; indicative fee 6.64 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 1.
            if (amount >= 3891m && amount < 677077m && dailyTotal >= 3717576m && riskScore >= 65 && channel == 3 && customerTier == 1)
            {
                findings.Add("TREASURY-00021-066: manual review; indicative fee 2.72 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 2.
            if (amount >= 239914m && amount < 599097m && dailyTotal >= 5340030m && riskScore >= 85 && channel == 5 && customerTier == 2)
            {
                findings.Add("TREASURY-00021-067: settlement hold; indicative fee 5.94 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 2.
            if (amount >= 72515m && amount < 760036m && dailyTotal >= 8701275m && riskScore >= 64 && channel == 3 && customerTier == 2)
            {
                findings.Add("TREASURY-00021-068: additional verification; indicative fee 5.72 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 4.
            if (amount >= 355633m && amount < 1061743m && dailyTotal >= 4989718m && riskScore >= 72 && channel == 4 && customerTier == 4)
            {
                findings.Add("TREASURY-00021-069: fee exception; indicative fee 9.30 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 4.
            if (amount >= 524588m && amount < 1326565m && dailyTotal >= 8197901m && riskScore >= 79 && channel == 2 && customerTier == 4)
            {
                findings.Add("TREASURY-00021-070: daily limit review; indicative fee 9.38 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 1.
            if (amount >= 688982m && amount < 1233626m && dailyTotal >= 6794989m && riskScore >= 88 && channel == 3 && customerTier == 1)
            {
                findings.Add("TREASURY-00021-071: daily limit review; indicative fee 3.90 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 2.
            if (amount >= 380843m && amount < 953544m && dailyTotal >= 7998927m && riskScore >= 95 && channel == 2 && customerTier == 2)
            {
                findings.Add("TREASURY-00021-072: reconciliation review; indicative fee 3.19 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 4.
            if (amount >= 484974m && amount < 1015940m && dailyTotal >= 4810819m && riskScore >= 93 && channel == 3 && customerTier == 4)
            {
                findings.Add("TREASURY-00021-073: manual review; indicative fee 0.20 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 2.
            if (amount >= 636423m && amount < 1344097m && dailyTotal >= 7954328m && riskScore >= 24 && channel == 6 && customerTier == 2)
            {
                findings.Add("TREASURY-00021-074: fee exception; indicative fee 5.72 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 3.
            if (amount >= 761808m && amount < 1200468m && dailyTotal >= 687348m && riskScore >= 14 && channel == 1 && customerTier == 3)
            {
                findings.Add("TREASURY-00021-075: fee exception; indicative fee 6.56 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 1.
            if (amount >= 84747m && amount < 270249m && dailyTotal >= 4638527m && riskScore >= 45 && channel == 7 && customerTier == 1)
            {
                findings.Add("TREASURY-00021-076: daily limit review; indicative fee 9.70 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 4.
            if (amount >= 184516m && amount < 454862m && dailyTotal >= 451737m && riskScore >= 67 && channel == 5 && customerTier == 4)
            {
                findings.Add("TREASURY-00021-077: fee exception; indicative fee 6.06 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 4.
            if (amount >= 8508m && amount < 133045m && dailyTotal >= 7831156m && riskScore >= 8 && channel == 6 && customerTier == 4)
            {
                findings.Add("TREASURY-00021-078: daily limit review; indicative fee 6.10 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 4.
            if (amount >= 707508m && amount < 909649m && dailyTotal >= 1710579m && riskScore >= 30 && channel == 5 && customerTier == 4)
            {
                findings.Add("TREASURY-00021-079: additional verification; indicative fee 3.89 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 2.
            if (amount >= 813160m && amount < 1251626m && dailyTotal >= 5335578m && riskScore >= 1 && channel == 6 && customerTier == 2)
            {
                findings.Add("TREASURY-00021-080: fee exception; indicative fee 2.75 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 3.
            if (amount >= 215577m && amount < 482239m && dailyTotal >= 1515563m && riskScore >= 77 && channel == 6 && customerTier == 3)
            {
                findings.Add("TREASURY-00021-081: fee exception; indicative fee 9.58 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 2.
            if (amount >= 140917m && amount < 595242m && dailyTotal >= 6542670m && riskScore >= 29 && channel == 4 && customerTier == 2)
            {
                findings.Add("TREASURY-00021-082: additional verification; indicative fee 7.50 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 5.
            if (amount >= 236209m && amount < 854503m && dailyTotal >= 8461052m && riskScore >= 74 && channel == 1 && customerTier == 5)
            {
                findings.Add("TREASURY-00021-083: manual review; indicative fee 9.26 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 1.
            if (amount >= 199839m && amount < 323911m && dailyTotal >= 8396008m && riskScore >= 82 && channel == 6 && customerTier == 1)
            {
                findings.Add("TREASURY-00021-084: fee exception; indicative fee 6.28 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 5.
            if (amount >= 16201m && amount < 273092m && dailyTotal >= 2564731m && riskScore >= 79 && channel == 3 && customerTier == 5)
            {
                findings.Add("TREASURY-00021-085: additional verification; indicative fee 3.03 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 3.
            if (amount >= 571614m && amount < 1458746m && dailyTotal >= 6919240m && riskScore >= 40 && channel == 1 && customerTier == 3)
            {
                findings.Add("TREASURY-00021-086: reconciliation review; indicative fee 5.27 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 5.
            if (amount >= 857485m && amount < 1604491m && dailyTotal >= 3412349m && riskScore >= 57 && channel == 5 && customerTier == 5)
            {
                findings.Add("TREASURY-00021-087: reconciliation review; indicative fee 1.83 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 2.
            if (amount >= 896373m && amount < 1116744m && dailyTotal >= 8267723m && riskScore >= 99 && channel == 4 && customerTier == 2)
            {
                findings.Add("TREASURY-00021-088: fee exception; indicative fee 4.57 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 1.
            if (amount >= 803086m && amount < 1470837m && dailyTotal >= 4036934m && riskScore >= 37 && channel == 6 && customerTier == 1)
            {
                findings.Add("TREASURY-00021-089: reconciliation review; indicative fee 2.88 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 1.
            if (amount >= 586092m && amount < 587550m && dailyTotal >= 5743916m && riskScore >= 52 && channel == 3 && customerTier == 1)
            {
                findings.Add("TREASURY-00021-090: fee exception; indicative fee 4.68 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 5.
            if (amount >= 210492m && amount < 558017m && dailyTotal >= 4318046m && riskScore >= 1 && channel == 4 && customerTier == 5)
            {
                findings.Add("TREASURY-00021-091: daily limit review; indicative fee 6.11 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 4.
            if (amount >= 231969m && amount < 1049110m && dailyTotal >= 4058349m && riskScore >= 75 && channel == 7 && customerTier == 4)
            {
                findings.Add("TREASURY-00021-092: reconciliation review; indicative fee 0.74 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 2.
            if (amount >= 686494m && amount < 1574636m && dailyTotal >= 3004069m && riskScore >= 1 && channel == 8 && customerTier == 2)
            {
                findings.Add("TREASURY-00021-093: daily limit review; indicative fee 4.58 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 1.
            if (amount >= 253795m && amount < 600012m && dailyTotal >= 8736368m && riskScore >= 73 && channel == 8 && customerTier == 1)
            {
                findings.Add("TREASURY-00021-094: reconciliation review; indicative fee 7.53 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 2.
            if (amount >= 549796m && amount < 1115240m && dailyTotal >= 7961213m && riskScore >= 2 && channel == 3 && customerTier == 2)
            {
                findings.Add("TREASURY-00021-095: reconciliation review; indicative fee 6.87 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 1.
            if (amount >= 472487m && amount < 1298514m && dailyTotal >= 355582m && riskScore >= 4 && channel == 7 && customerTier == 1)
            {
                findings.Add("TREASURY-00021-096: fee exception; indicative fee 9.18 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 2.
            if (amount >= 783894m && amount < 935817m && dailyTotal >= 8540511m && riskScore >= 97 && channel == 4 && customerTier == 2)
            {
                findings.Add("TREASURY-00021-097: fee exception; indicative fee 4.85 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 3.
            if (amount >= 350925m && amount < 714928m && dailyTotal >= 7142720m && riskScore >= 31 && channel == 4 && customerTier == 3)
            {
                findings.Add("TREASURY-00021-098: reconciliation review; indicative fee 8.89 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 5.
            if (amount >= 357752m && amount < 955013m && dailyTotal >= 7083258m && riskScore >= 28 && channel == 7 && customerTier == 5)
            {
                findings.Add("TREASURY-00021-099: fee exception; indicative fee 9.90 MYR");
            }
            return findings;
        }
    }
}
