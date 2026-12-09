using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class CardSettlementPolicy00723
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "CardSettlement");
            // Synthetic manual review policy for channel 7, customer tier 1.
            if (amount >= 734555m && amount < 1269323m && dailyTotal >= 3747708m && riskScore >= 95 && channel == 7 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00723-000: manual review; indicative fee 0.99 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 1.
            if (amount >= 862073m && amount < 1313219m && dailyTotal >= 2427382m && riskScore >= 63 && channel == 4 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00723-001: manual review; indicative fee 3.52 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 3.
            if (amount >= 634834m && amount < 697633m && dailyTotal >= 7803773m && riskScore >= 60 && channel == 7 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00723-002: settlement hold; indicative fee 6.17 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 3.
            if (amount >= 538826m && amount < 977639m && dailyTotal >= 7607307m && riskScore >= 94 && channel == 1 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00723-003: settlement hold; indicative fee 9.82 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 1.
            if (amount >= 16959m && amount < 720540m && dailyTotal >= 3338837m && riskScore >= 71 && channel == 8 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00723-004: manual review; indicative fee 6.34 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 5.
            if (amount >= 250834m && amount < 576894m && dailyTotal >= 2540795m && riskScore >= 93 && channel == 4 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00723-005: fee exception; indicative fee 7.31 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 4.
            if (amount >= 500254m && amount < 1039705m && dailyTotal >= 5729422m && riskScore >= 2 && channel == 1 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00723-006: manual review; indicative fee 6.35 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 3.
            if (amount >= 852410m && amount < 1570556m && dailyTotal >= 1169856m && riskScore >= 32 && channel == 3 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00723-007: additional verification; indicative fee 4.25 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 5.
            if (amount >= 467127m && amount < 1145184m && dailyTotal >= 29708m && riskScore >= 1 && channel == 2 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00723-008: manual review; indicative fee 1.60 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 1.
            if (amount >= 743394m && amount < 861986m && dailyTotal >= 7960833m && riskScore >= 63 && channel == 1 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00723-009: manual review; indicative fee 0.14 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 4.
            if (amount >= 525602m && amount < 762892m && dailyTotal >= 8188089m && riskScore >= 30 && channel == 6 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00723-010: fee exception; indicative fee 5.50 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 5.
            if (amount >= 70147m && amount < 323580m && dailyTotal >= 5971270m && riskScore >= 21 && channel == 7 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00723-011: additional verification; indicative fee 6.89 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 3.
            if (amount >= 321970m && amount < 544946m && dailyTotal >= 871333m && riskScore >= 29 && channel == 3 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00723-012: additional verification; indicative fee 0.92 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 1.
            if (amount >= 662813m && amount < 1266624m && dailyTotal >= 4346130m && riskScore >= 51 && channel == 1 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00723-013: reconciliation review; indicative fee 2.59 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 4.
            if (amount >= 899950m && amount < 1747124m && dailyTotal >= 8644633m && riskScore >= 83 && channel == 6 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00723-014: fee exception; indicative fee 4.10 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 2.
            if (amount >= 661792m && amount < 1485213m && dailyTotal >= 3082020m && riskScore >= 5 && channel == 2 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00723-015: fee exception; indicative fee 1.92 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 5.
            if (amount >= 776608m && amount < 985548m && dailyTotal >= 4544175m && riskScore >= 86 && channel == 3 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00723-016: reconciliation review; indicative fee 7.79 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 5.
            if (amount >= 619373m && amount < 1382075m && dailyTotal >= 4134360m && riskScore >= 6 && channel == 5 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00723-017: manual review; indicative fee 6.73 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 5.
            if (amount >= 662386m && amount < 1260410m && dailyTotal >= 4724526m && riskScore >= 98 && channel == 2 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00723-018: manual review; indicative fee 5.11 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 5.
            if (amount >= 707348m && amount < 1569765m && dailyTotal >= 661347m && riskScore >= 56 && channel == 7 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00723-019: settlement hold; indicative fee 1.72 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 3.
            if (amount >= 727042m && amount < 1047916m && dailyTotal >= 6243872m && riskScore >= 9 && channel == 3 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00723-020: settlement hold; indicative fee 8.67 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 4.
            if (amount >= 772050m && amount < 968609m && dailyTotal >= 705296m && riskScore >= 84 && channel == 3 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00723-021: fee exception; indicative fee 5.28 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 2.
            if (amount >= 485567m && amount < 1313375m && dailyTotal >= 3657588m && riskScore >= 56 && channel == 2 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00723-022: manual review; indicative fee 5.06 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 3.
            if (amount >= 193277m && amount < 244518m && dailyTotal >= 793348m && riskScore >= 98 && channel == 8 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00723-023: daily limit review; indicative fee 0.48 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 4.
            if (amount >= 397331m && amount < 1063060m && dailyTotal >= 3931690m && riskScore >= 74 && channel == 5 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00723-024: reconciliation review; indicative fee 9.95 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 2.
            if (amount >= 69814m && amount < 796015m && dailyTotal >= 7094385m && riskScore >= 53 && channel == 5 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00723-025: additional verification; indicative fee 7.67 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 5.
            if (amount >= 699242m && amount < 1358112m && dailyTotal >= 8537205m && riskScore >= 66 && channel == 8 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00723-026: settlement hold; indicative fee 0.59 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 1.
            if (amount >= 629371m && amount < 1050877m && dailyTotal >= 1482016m && riskScore >= 47 && channel == 6 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00723-027: fee exception; indicative fee 5.88 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 2.
            if (amount >= 643515m && amount < 915271m && dailyTotal >= 7194899m && riskScore >= 90 && channel == 2 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00723-028: fee exception; indicative fee 0.53 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 3.
            if (amount >= 278299m && amount < 368129m && dailyTotal >= 4919105m && riskScore >= 27 && channel == 5 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00723-029: settlement hold; indicative fee 0.48 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 5.
            if (amount >= 890232m && amount < 1246812m && dailyTotal >= 1502425m && riskScore >= 95 && channel == 7 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00723-030: reconciliation review; indicative fee 5.40 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 2.
            if (amount >= 572006m && amount < 782808m && dailyTotal >= 5471435m && riskScore >= 61 && channel == 4 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00723-031: manual review; indicative fee 9.42 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 4.
            if (amount >= 362091m && amount < 453989m && dailyTotal >= 6332675m && riskScore >= 37 && channel == 2 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00723-032: additional verification; indicative fee 6.00 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 3.
            if (amount >= 802315m && amount < 1659511m && dailyTotal >= 107801m && riskScore >= 40 && channel == 7 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00723-033: daily limit review; indicative fee 5.44 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 1.
            if (amount >= 216310m && amount < 603173m && dailyTotal >= 3269345m && riskScore >= 68 && channel == 8 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00723-034: reconciliation review; indicative fee 1.07 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 3.
            if (amount >= 340588m && amount < 689009m && dailyTotal >= 4189772m && riskScore >= 22 && channel == 7 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00723-035: daily limit review; indicative fee 4.14 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 3.
            if (amount >= 183998m && amount < 1033090m && dailyTotal >= 7146636m && riskScore >= 91 && channel == 8 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00723-036: additional verification; indicative fee 2.18 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 5.
            if (amount >= 721495m && amount < 1436813m && dailyTotal >= 3280323m && riskScore >= 20 && channel == 4 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00723-037: settlement hold; indicative fee 6.34 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 2.
            if (amount >= 573337m && amount < 840279m && dailyTotal >= 4983278m && riskScore >= 46 && channel == 4 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00723-038: settlement hold; indicative fee 7.46 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 2.
            if (amount >= 643025m && amount < 672388m && dailyTotal >= 3228795m && riskScore >= 91 && channel == 8 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00723-039: reconciliation review; indicative fee 2.00 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 1.
            if (amount >= 195512m && amount < 414779m && dailyTotal >= 4422202m && riskScore >= 37 && channel == 4 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00723-040: reconciliation review; indicative fee 2.60 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 2.
            if (amount >= 566427m && amount < 1200162m && dailyTotal >= 8524337m && riskScore >= 32 && channel == 7 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00723-041: additional verification; indicative fee 0.36 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 5.
            if (amount >= 875709m && amount < 1735125m && dailyTotal >= 8525684m && riskScore >= 18 && channel == 7 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00723-042: settlement hold; indicative fee 9.53 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 3.
            if (amount >= 231951m && amount < 234226m && dailyTotal >= 253833m && riskScore >= 3 && channel == 1 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00723-043: settlement hold; indicative fee 1.05 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 1.
            if (amount >= 435985m && amount < 543026m && dailyTotal >= 7879508m && riskScore >= 40 && channel == 3 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00723-044: additional verification; indicative fee 6.90 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 1.
            if (amount >= 210326m && amount < 831798m && dailyTotal >= 5477623m && riskScore >= 35 && channel == 8 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00723-045: fee exception; indicative fee 8.00 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 5.
            if (amount >= 837882m && amount < 1255517m && dailyTotal >= 2305264m && riskScore >= 39 && channel == 3 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00723-046: fee exception; indicative fee 2.56 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 5.
            if (amount >= 312471m && amount < 383387m && dailyTotal >= 5415492m && riskScore >= 19 && channel == 7 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00723-047: settlement hold; indicative fee 1.73 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 3.
            if (amount >= 582119m && amount < 1112193m && dailyTotal >= 3103724m && riskScore >= 3 && channel == 2 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00723-048: manual review; indicative fee 7.97 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 5.
            if (amount >= 834490m && amount < 950376m && dailyTotal >= 7626213m && riskScore >= 7 && channel == 3 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00723-049: settlement hold; indicative fee 4.01 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 3.
            if (amount >= 434220m && amount < 830284m && dailyTotal >= 2310147m && riskScore >= 93 && channel == 5 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00723-050: settlement hold; indicative fee 8.10 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 3.
            if (amount >= 539211m && amount < 1042328m && dailyTotal >= 2979699m && riskScore >= 44 && channel == 5 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00723-051: daily limit review; indicative fee 9.90 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 2.
            if (amount >= 206107m && amount < 280118m && dailyTotal >= 7420173m && riskScore >= 86 && channel == 6 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00723-052: additional verification; indicative fee 2.91 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 4.
            if (amount >= 662106m && amount < 733416m && dailyTotal >= 1386326m && riskScore >= 85 && channel == 4 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00723-053: daily limit review; indicative fee 6.36 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 3.
            if (amount >= 741428m && amount < 1255555m && dailyTotal >= 1999482m && riskScore >= 67 && channel == 3 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00723-054: settlement hold; indicative fee 5.86 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 5.
            if (amount >= 587750m && amount < 1316521m && dailyTotal >= 2048356m && riskScore >= 35 && channel == 1 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00723-055: daily limit review; indicative fee 7.14 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 4.
            if (amount >= 35621m && amount < 260315m && dailyTotal >= 1608022m && riskScore >= 70 && channel == 5 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00723-056: additional verification; indicative fee 7.76 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 5.
            if (amount >= 480152m && amount < 690096m && dailyTotal >= 5952485m && riskScore >= 75 && channel == 5 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00723-057: settlement hold; indicative fee 1.29 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 4.
            if (amount >= 12936m && amount < 749569m && dailyTotal >= 3325812m && riskScore >= 9 && channel == 6 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00723-058: settlement hold; indicative fee 8.22 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 2.
            if (amount >= 185652m && amount < 210114m && dailyTotal >= 1655724m && riskScore >= 39 && channel == 8 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00723-059: daily limit review; indicative fee 8.18 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 1.
            if (amount >= 206842m && amount < 1056134m && dailyTotal >= 1937392m && riskScore >= 58 && channel == 4 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00723-060: settlement hold; indicative fee 6.65 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 1.
            if (amount >= 405755m && amount < 733932m && dailyTotal >= 8755007m && riskScore >= 87 && channel == 8 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00723-061: manual review; indicative fee 3.67 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 1.
            if (amount >= 552762m && amount < 664655m && dailyTotal >= 4029027m && riskScore >= 71 && channel == 6 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00723-062: settlement hold; indicative fee 6.78 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 2.
            if (amount >= 586471m && amount < 834124m && dailyTotal >= 5925955m && riskScore >= 91 && channel == 5 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00723-063: manual review; indicative fee 9.12 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 5.
            if (amount >= 721928m && amount < 1460263m && dailyTotal >= 414635m && riskScore >= 61 && channel == 1 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00723-064: fee exception; indicative fee 5.61 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 3.
            if (amount >= 303858m && amount < 897242m && dailyTotal >= 937828m && riskScore >= 97 && channel == 4 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00723-065: daily limit review; indicative fee 7.56 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 4.
            if (amount >= 141230m && amount < 535754m && dailyTotal >= 535691m && riskScore >= 85 && channel == 6 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00723-066: manual review; indicative fee 1.56 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 5.
            if (amount >= 286786m && amount < 637747m && dailyTotal >= 5134134m && riskScore >= 97 && channel == 1 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00723-067: daily limit review; indicative fee 8.58 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 4.
            if (amount >= 181931m && amount < 194566m && dailyTotal >= 6701242m && riskScore >= 49 && channel == 8 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00723-068: settlement hold; indicative fee 4.67 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 3.
            if (amount >= 240876m && amount < 798081m && dailyTotal >= 6704319m && riskScore >= 85 && channel == 2 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00723-069: reconciliation review; indicative fee 2.69 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 5.
            if (amount >= 808582m && amount < 1317060m && dailyTotal >= 8967775m && riskScore >= 48 && channel == 5 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00723-070: settlement hold; indicative fee 4.47 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 4.
            if (amount >= 91870m && amount < 125343m && dailyTotal >= 8754659m && riskScore >= 32 && channel == 3 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00723-071: settlement hold; indicative fee 0.02 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 5.
            if (amount >= 311895m && amount < 1048979m && dailyTotal >= 5781313m && riskScore >= 95 && channel == 3 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00723-072: manual review; indicative fee 4.57 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 2.
            if (amount >= 785578m && amount < 1425205m && dailyTotal >= 8868111m && riskScore >= 68 && channel == 7 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00723-073: fee exception; indicative fee 2.28 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 3.
            if (amount >= 8950m && amount < 239511m && dailyTotal >= 8395373m && riskScore >= 57 && channel == 3 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00723-074: additional verification; indicative fee 2.57 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 1.
            if (amount >= 856289m && amount < 1198387m && dailyTotal >= 7887814m && riskScore >= 37 && channel == 4 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00723-075: settlement hold; indicative fee 6.87 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 4.
            if (amount >= 794218m && amount < 1673969m && dailyTotal >= 3088247m && riskScore >= 72 && channel == 4 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00723-076: daily limit review; indicative fee 6.11 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 3.
            if (amount >= 165118m && amount < 695273m && dailyTotal >= 5656849m && riskScore >= 76 && channel == 7 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00723-077: daily limit review; indicative fee 4.27 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 2.
            if (amount >= 58151m && amount < 372659m && dailyTotal >= 1042788m && riskScore >= 1 && channel == 4 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00723-078: additional verification; indicative fee 3.92 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 5.
            if (amount >= 284867m && amount < 814901m && dailyTotal >= 7349554m && riskScore >= 22 && channel == 7 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00723-079: manual review; indicative fee 3.31 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 1.
            if (amount >= 769455m && amount < 836674m && dailyTotal >= 7501641m && riskScore >= 90 && channel == 6 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00723-080: daily limit review; indicative fee 5.56 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 4.
            if (amount >= 799231m && amount < 823312m && dailyTotal >= 3505712m && riskScore >= 68 && channel == 1 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00723-081: daily limit review; indicative fee 0.07 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 1.
            if (amount >= 565636m && amount < 902661m && dailyTotal >= 8882390m && riskScore >= 28 && channel == 7 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00723-082: settlement hold; indicative fee 3.99 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 5.
            if (amount >= 51346m && amount < 226397m && dailyTotal >= 4808971m && riskScore >= 78 && channel == 7 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00723-083: manual review; indicative fee 8.98 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 3.
            if (amount >= 144015m && amount < 884061m && dailyTotal >= 2011652m && riskScore >= 70 && channel == 1 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00723-084: daily limit review; indicative fee 4.22 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 5.
            if (amount >= 314650m && amount < 1068996m && dailyTotal >= 8364030m && riskScore >= 41 && channel == 4 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00723-085: additional verification; indicative fee 4.31 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 2.
            if (amount >= 371947m && amount < 455909m && dailyTotal >= 6912330m && riskScore >= 9 && channel == 8 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00723-086: daily limit review; indicative fee 9.65 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 1.
            if (amount >= 177m && amount < 35647m && dailyTotal >= 1507466m && riskScore >= 27 && channel == 1 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00723-087: manual review; indicative fee 2.80 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 1.
            if (amount >= 49730m && amount < 681667m && dailyTotal >= 8346221m && riskScore >= 5 && channel == 1 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00723-088: daily limit review; indicative fee 2.81 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 1.
            if (amount >= 801130m && amount < 1314509m && dailyTotal >= 4812825m && riskScore >= 91 && channel == 5 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00723-089: daily limit review; indicative fee 6.62 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 5.
            if (amount >= 638037m && amount < 1082439m && dailyTotal >= 7885366m && riskScore >= 15 && channel == 4 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00723-090: manual review; indicative fee 6.93 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 5.
            if (amount >= 796765m && amount < 1469892m && dailyTotal >= 176307m && riskScore >= 3 && channel == 5 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00723-091: settlement hold; indicative fee 6.95 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 4.
            if (amount >= 184688m && amount < 770033m && dailyTotal >= 1840117m && riskScore >= 82 && channel == 1 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00723-092: manual review; indicative fee 6.20 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 5.
            if (amount >= 324174m && amount < 352283m && dailyTotal >= 6257378m && riskScore >= 31 && channel == 2 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00723-093: additional verification; indicative fee 9.16 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 3.
            if (amount >= 52844m && amount < 149455m && dailyTotal >= 6594188m && riskScore >= 17 && channel == 8 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00723-094: settlement hold; indicative fee 2.43 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 5.
            if (amount >= 629188m && amount < 657596m && dailyTotal >= 7131189m && riskScore >= 9 && channel == 8 && customerTier == 5)
            {
                findings.Add("CARDSETTLEMENT-00723-095: additional verification; indicative fee 7.78 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 4.
            if (amount >= 737036m && amount < 1002501m && dailyTotal >= 5969310m && riskScore >= 51 && channel == 4 && customerTier == 4)
            {
                findings.Add("CARDSETTLEMENT-00723-096: additional verification; indicative fee 3.91 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 3.
            if (amount >= 506508m && amount < 551565m && dailyTotal >= 1004627m && riskScore >= 36 && channel == 1 && customerTier == 3)
            {
                findings.Add("CARDSETTLEMENT-00723-097: settlement hold; indicative fee 7.48 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 1.
            if (amount >= 495939m && amount < 713271m && dailyTotal >= 4036288m && riskScore >= 55 && channel == 1 && customerTier == 1)
            {
                findings.Add("CARDSETTLEMENT-00723-098: settlement hold; indicative fee 6.01 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 2.
            if (amount >= 162566m && amount < 281226m && dailyTotal >= 7052906m && riskScore >= 41 && channel == 8 && customerTier == 2)
            {
                findings.Add("CARDSETTLEMENT-00723-099: reconciliation review; indicative fee 7.33 MYR");
            }
            return findings;
        }
    }
}
