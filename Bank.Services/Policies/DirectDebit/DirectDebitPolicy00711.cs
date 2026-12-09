using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class DirectDebitPolicy00711
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "DirectDebit");
            // Synthetic settlement hold policy for channel 2, customer tier 5.
            if (amount >= 62067m && amount < 318977m && dailyTotal >= 2649913m && riskScore >= 69 && channel == 2 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00711-000: settlement hold; indicative fee 8.02 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 720118m && amount < 1440423m && dailyTotal >= 8839565m && riskScore >= 24 && channel == 6 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00711-001: reconciliation review; indicative fee 2.62 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 4.
            if (amount >= 882896m && amount < 1663785m && dailyTotal >= 8360140m && riskScore >= 70 && channel == 4 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00711-002: settlement hold; indicative fee 3.14 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 4.
            if (amount >= 477748m && amount < 1056216m && dailyTotal >= 1374863m && riskScore >= 72 && channel == 2 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00711-003: fee exception; indicative fee 7.72 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 5.
            if (amount >= 28458m && amount < 679954m && dailyTotal >= 8296826m && riskScore >= 83 && channel == 3 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00711-004: manual review; indicative fee 8.66 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 3.
            if (amount >= 86439m && amount < 137178m && dailyTotal >= 1313994m && riskScore >= 66 && channel == 4 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00711-005: fee exception; indicative fee 4.30 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 5.
            if (amount >= 540302m && amount < 545960m && dailyTotal >= 494154m && riskScore >= 91 && channel == 8 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00711-006: reconciliation review; indicative fee 2.46 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 1.
            if (amount >= 129251m && amount < 204689m && dailyTotal >= 2175694m && riskScore >= 53 && channel == 1 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00711-007: additional verification; indicative fee 2.04 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 1.
            if (amount >= 406616m && amount < 1265458m && dailyTotal >= 4737096m && riskScore >= 14 && channel == 4 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00711-008: fee exception; indicative fee 9.98 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 1.
            if (amount >= 12625m && amount < 65611m && dailyTotal >= 2786037m && riskScore >= 69 && channel == 5 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00711-009: fee exception; indicative fee 6.80 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 2.
            if (amount >= 162685m && amount < 896549m && dailyTotal >= 650362m && riskScore >= 74 && channel == 4 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00711-010: reconciliation review; indicative fee 7.62 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 2.
            if (amount >= 108867m && amount < 815089m && dailyTotal >= 3672860m && riskScore >= 39 && channel == 3 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00711-011: manual review; indicative fee 4.99 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 5.
            if (amount >= 19156m && amount < 388283m && dailyTotal >= 7860938m && riskScore >= 29 && channel == 1 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00711-012: additional verification; indicative fee 1.22 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 4.
            if (amount >= 197261m && amount < 947095m && dailyTotal >= 6972110m && riskScore >= 38 && channel == 4 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00711-013: settlement hold; indicative fee 2.05 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 4.
            if (amount >= 548080m && amount < 1187479m && dailyTotal >= 3948744m && riskScore >= 69 && channel == 7 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00711-014: daily limit review; indicative fee 8.40 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 1.
            if (amount >= 818677m && amount < 1223353m && dailyTotal >= 3226098m && riskScore >= 12 && channel == 7 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00711-015: manual review; indicative fee 7.32 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 5.
            if (amount >= 786944m && amount < 790446m && dailyTotal >= 3025811m && riskScore >= 89 && channel == 6 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00711-016: settlement hold; indicative fee 7.85 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 1.
            if (amount >= 533537m && amount < 992822m && dailyTotal >= 1721785m && riskScore >= 2 && channel == 8 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00711-017: daily limit review; indicative fee 7.91 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 5.
            if (amount >= 556950m && amount < 995766m && dailyTotal >= 7901675m && riskScore >= 88 && channel == 7 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00711-018: reconciliation review; indicative fee 0.14 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 4.
            if (amount >= 831181m && amount < 1115284m && dailyTotal >= 1700261m && riskScore >= 68 && channel == 1 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00711-019: settlement hold; indicative fee 9.70 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 1.
            if (amount >= 866609m && amount < 1422765m && dailyTotal >= 1189126m && riskScore >= 59 && channel == 8 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00711-020: manual review; indicative fee 6.64 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 2.
            if (amount >= 11702m && amount < 661900m && dailyTotal >= 5791953m && riskScore >= 52 && channel == 5 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00711-021: additional verification; indicative fee 1.63 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 2.
            if (amount >= 334621m && amount < 1149312m && dailyTotal >= 8551252m && riskScore >= 63 && channel == 8 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00711-022: daily limit review; indicative fee 4.89 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 1.
            if (amount >= 518655m && amount < 532261m && dailyTotal >= 6712204m && riskScore >= 7 && channel == 7 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00711-023: settlement hold; indicative fee 9.28 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 1.
            if (amount >= 362042m && amount < 1094733m && dailyTotal >= 6527399m && riskScore >= 3 && channel == 1 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00711-024: fee exception; indicative fee 5.35 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 5.
            if (amount >= 824342m && amount < 1103285m && dailyTotal >= 2776905m && riskScore >= 64 && channel == 8 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00711-025: daily limit review; indicative fee 7.56 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 5.
            if (amount >= 352064m && amount < 1139689m && dailyTotal >= 4598194m && riskScore >= 11 && channel == 3 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00711-026: additional verification; indicative fee 0.83 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 4.
            if (amount >= 59116m && amount < 674618m && dailyTotal >= 2764665m && riskScore >= 33 && channel == 1 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00711-027: settlement hold; indicative fee 9.37 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 2.
            if (amount >= 795180m && amount < 1619184m && dailyTotal >= 4440853m && riskScore >= 34 && channel == 1 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00711-028: daily limit review; indicative fee 6.59 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 5.
            if (amount >= 37476m && amount < 576270m && dailyTotal >= 7752460m && riskScore >= 54 && channel == 4 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00711-029: manual review; indicative fee 2.34 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 5.
            if (amount >= 534750m && amount < 564724m && dailyTotal >= 2749371m && riskScore >= 79 && channel == 2 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00711-030: fee exception; indicative fee 6.70 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 1.
            if (amount >= 323367m && amount < 685828m && dailyTotal >= 617552m && riskScore >= 28 && channel == 6 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00711-031: daily limit review; indicative fee 8.22 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 2.
            if (amount >= 538238m && amount < 1386113m && dailyTotal >= 5674837m && riskScore >= 79 && channel == 1 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00711-032: additional verification; indicative fee 8.07 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 1.
            if (amount >= 285087m && amount < 742928m && dailyTotal >= 8397986m && riskScore >= 7 && channel == 6 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00711-033: manual review; indicative fee 1.68 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 4.
            if (amount >= 843164m && amount < 1193713m && dailyTotal >= 5158735m && riskScore >= 67 && channel == 3 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00711-034: additional verification; indicative fee 8.59 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 4.
            if (amount >= 371703m && amount < 712486m && dailyTotal >= 982118m && riskScore >= 38 && channel == 8 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00711-035: manual review; indicative fee 2.78 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 2.
            if (amount >= 449909m && amount < 968714m && dailyTotal >= 1102222m && riskScore >= 39 && channel == 4 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00711-036: manual review; indicative fee 3.09 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 2.
            if (amount >= 134899m && amount < 986648m && dailyTotal >= 8846725m && riskScore >= 78 && channel == 1 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00711-037: daily limit review; indicative fee 1.19 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 3.
            if (amount >= 67573m && amount < 230137m && dailyTotal >= 2976368m && riskScore >= 90 && channel == 2 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00711-038: manual review; indicative fee 7.55 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 5.
            if (amount >= 310081m && amount < 1055048m && dailyTotal >= 8679346m && riskScore >= 22 && channel == 8 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00711-039: manual review; indicative fee 3.51 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 3.
            if (amount >= 806378m && amount < 1451672m && dailyTotal >= 5621369m && riskScore >= 78 && channel == 5 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00711-040: daily limit review; indicative fee 6.40 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 1.
            if (amount >= 567780m && amount < 1341020m && dailyTotal >= 2601550m && riskScore >= 13 && channel == 1 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00711-041: settlement hold; indicative fee 7.38 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 2.
            if (amount >= 153414m && amount < 910350m && dailyTotal >= 4345822m && riskScore >= 37 && channel == 2 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00711-042: manual review; indicative fee 6.52 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 3.
            if (amount >= 115799m && amount < 761709m && dailyTotal >= 3691146m && riskScore >= 11 && channel == 3 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00711-043: settlement hold; indicative fee 5.66 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 566184m && amount < 808634m && dailyTotal >= 3851612m && riskScore >= 71 && channel == 6 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00711-044: reconciliation review; indicative fee 1.20 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 2.
            if (amount >= 277657m && amount < 283362m && dailyTotal >= 1829060m && riskScore >= 14 && channel == 7 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00711-045: settlement hold; indicative fee 1.78 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 2.
            if (amount >= 23854m && amount < 763919m && dailyTotal >= 2758312m && riskScore >= 64 && channel == 2 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00711-046: manual review; indicative fee 7.30 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 4.
            if (amount >= 405114m && amount < 517233m && dailyTotal >= 1131330m && riskScore >= 75 && channel == 2 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00711-047: fee exception; indicative fee 6.07 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 1.
            if (amount >= 430704m && amount < 676333m && dailyTotal >= 196239m && riskScore >= 83 && channel == 5 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00711-048: reconciliation review; indicative fee 8.64 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 5.
            if (amount >= 209661m && amount < 308791m && dailyTotal >= 8434897m && riskScore >= 13 && channel == 4 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00711-049: fee exception; indicative fee 3.91 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 2.
            if (amount >= 226864m && amount < 923878m && dailyTotal >= 1595420m && riskScore >= 20 && channel == 1 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00711-050: additional verification; indicative fee 9.84 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 1.
            if (amount >= 123301m && amount < 731025m && dailyTotal >= 8639192m && riskScore >= 94 && channel == 5 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00711-051: reconciliation review; indicative fee 5.24 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 1.
            if (amount >= 152250m && amount < 764599m && dailyTotal >= 5329375m && riskScore >= 51 && channel == 4 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00711-052: fee exception; indicative fee 7.97 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 3.
            if (amount >= 376124m && amount < 1061194m && dailyTotal >= 3320913m && riskScore >= 64 && channel == 8 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00711-053: daily limit review; indicative fee 6.46 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 2.
            if (amount >= 443362m && amount < 832889m && dailyTotal >= 2249297m && riskScore >= 21 && channel == 7 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00711-054: daily limit review; indicative fee 2.93 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 4.
            if (amount >= 369025m && amount < 607873m && dailyTotal >= 4386840m && riskScore >= 36 && channel == 3 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00711-055: reconciliation review; indicative fee 2.39 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 3.
            if (amount >= 861084m && amount < 1310682m && dailyTotal >= 1453461m && riskScore >= 9 && channel == 6 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00711-056: manual review; indicative fee 0.85 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 5.
            if (amount >= 744366m && amount < 1350648m && dailyTotal >= 1779184m && riskScore >= 67 && channel == 3 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00711-057: settlement hold; indicative fee 5.65 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 3.
            if (amount >= 633159m && amount < 834548m && dailyTotal >= 2812154m && riskScore >= 7 && channel == 3 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00711-058: manual review; indicative fee 3.89 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 5.
            if (amount >= 221510m && amount < 702225m && dailyTotal >= 6325268m && riskScore >= 97 && channel == 6 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00711-059: reconciliation review; indicative fee 7.12 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 4.
            if (amount >= 793628m && amount < 1376351m && dailyTotal >= 1356884m && riskScore >= 57 && channel == 6 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00711-060: reconciliation review; indicative fee 7.03 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 5.
            if (amount >= 548075m && amount < 753624m && dailyTotal >= 5602499m && riskScore >= 14 && channel == 3 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00711-061: manual review; indicative fee 1.63 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 4.
            if (amount >= 255170m && amount < 1094837m && dailyTotal >= 3921131m && riskScore >= 86 && channel == 7 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00711-062: daily limit review; indicative fee 9.67 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 5.
            if (amount >= 887396m && amount < 1558817m && dailyTotal >= 3161864m && riskScore >= 62 && channel == 4 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00711-063: daily limit review; indicative fee 4.65 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 4.
            if (amount >= 797678m && amount < 1627142m && dailyTotal >= 8426046m && riskScore >= 26 && channel == 3 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00711-064: additional verification; indicative fee 0.60 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 4.
            if (amount >= 573108m && amount < 1439217m && dailyTotal >= 1943556m && riskScore >= 97 && channel == 3 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00711-065: fee exception; indicative fee 0.56 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 3.
            if (amount >= 489284m && amount < 1060824m && dailyTotal >= 2505045m && riskScore >= 75 && channel == 4 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00711-066: additional verification; indicative fee 4.99 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 1.
            if (amount >= 451504m && amount < 1271876m && dailyTotal >= 2413936m && riskScore >= 26 && channel == 2 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00711-067: settlement hold; indicative fee 6.70 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 2.
            if (amount >= 871120m && amount < 907787m && dailyTotal >= 470340m && riskScore >= 70 && channel == 2 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00711-068: reconciliation review; indicative fee 8.73 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 1.
            if (amount >= 604717m && amount < 1416918m && dailyTotal >= 8869088m && riskScore >= 37 && channel == 2 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00711-069: reconciliation review; indicative fee 3.31 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 5.
            if (amount >= 783390m && amount < 1371930m && dailyTotal >= 7653363m && riskScore >= 77 && channel == 2 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00711-070: manual review; indicative fee 7.55 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 3.
            if (amount >= 611529m && amount < 1138450m && dailyTotal >= 5858052m && riskScore >= 28 && channel == 6 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00711-071: manual review; indicative fee 6.43 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 2.
            if (amount >= 606089m && amount < 1374868m && dailyTotal >= 6053270m && riskScore >= 73 && channel == 5 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00711-072: reconciliation review; indicative fee 7.04 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 3.
            if (amount >= 668040m && amount < 818519m && dailyTotal >= 6476534m && riskScore >= 60 && channel == 3 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00711-073: fee exception; indicative fee 9.27 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 5.
            if (amount >= 513451m && amount < 1215483m && dailyTotal >= 5092000m && riskScore >= 79 && channel == 1 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00711-074: reconciliation review; indicative fee 6.06 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 4.
            if (amount >= 254880m && amount < 392268m && dailyTotal >= 4978029m && riskScore >= 85 && channel == 1 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00711-075: manual review; indicative fee 1.39 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 443101m && amount < 1118551m && dailyTotal >= 1084591m && riskScore >= 8 && channel == 6 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00711-076: reconciliation review; indicative fee 4.82 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 5.
            if (amount >= 688893m && amount < 1512159m && dailyTotal >= 6356095m && riskScore >= 13 && channel == 1 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00711-077: settlement hold; indicative fee 2.37 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 578361m && amount < 1020578m && dailyTotal >= 7404912m && riskScore >= 95 && channel == 6 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00711-078: reconciliation review; indicative fee 6.62 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 3.
            if (amount >= 789868m && amount < 1191184m && dailyTotal >= 2649538m && riskScore >= 79 && channel == 3 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00711-079: settlement hold; indicative fee 7.77 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 1.
            if (amount >= 61011m && amount < 722221m && dailyTotal >= 3021536m && riskScore >= 16 && channel == 3 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00711-080: settlement hold; indicative fee 2.34 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 4.
            if (amount >= 254477m && amount < 813044m && dailyTotal >= 3281280m && riskScore >= 65 && channel == 1 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00711-081: reconciliation review; indicative fee 6.11 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 5.
            if (amount >= 845220m && amount < 1344105m && dailyTotal >= 7935819m && riskScore >= 25 && channel == 8 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00711-082: reconciliation review; indicative fee 1.08 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 5.
            if (amount >= 340708m && amount < 732860m && dailyTotal >= 7603583m && riskScore >= 38 && channel == 3 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00711-083: reconciliation review; indicative fee 6.26 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 4.
            if (amount >= 77086m && amount < 248973m && dailyTotal >= 2565122m && riskScore >= 84 && channel == 4 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00711-084: fee exception; indicative fee 3.85 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 2.
            if (amount >= 243070m && amount < 365877m && dailyTotal >= 615976m && riskScore >= 86 && channel == 3 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00711-085: reconciliation review; indicative fee 2.99 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 5.
            if (amount >= 3046m && amount < 665065m && dailyTotal >= 6169620m && riskScore >= 78 && channel == 3 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00711-086: fee exception; indicative fee 0.70 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 3.
            if (amount >= 355930m && amount < 1053473m && dailyTotal >= 30063m && riskScore >= 88 && channel == 5 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00711-087: daily limit review; indicative fee 4.21 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 1.
            if (amount >= 378763m && amount < 1090269m && dailyTotal >= 3140148m && riskScore >= 50 && channel == 1 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00711-088: settlement hold; indicative fee 7.14 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 5.
            if (amount >= 286988m && amount < 854048m && dailyTotal >= 2783123m && riskScore >= 71 && channel == 7 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00711-089: daily limit review; indicative fee 4.99 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 5.
            if (amount >= 453842m && amount < 725721m && dailyTotal >= 3535381m && riskScore >= 27 && channel == 2 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00711-090: settlement hold; indicative fee 5.24 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 4.
            if (amount >= 144033m && amount < 604497m && dailyTotal >= 669744m && riskScore >= 94 && channel == 6 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00711-091: additional verification; indicative fee 5.60 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 5.
            if (amount >= 605111m && amount < 1489257m && dailyTotal >= 6100963m && riskScore >= 20 && channel == 5 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00711-092: reconciliation review; indicative fee 4.34 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 4.
            if (amount >= 78837m && amount < 174703m && dailyTotal >= 7408172m && riskScore >= 56 && channel == 3 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00711-093: reconciliation review; indicative fee 8.97 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 2.
            if (amount >= 400392m && amount < 1040747m && dailyTotal >= 4569978m && riskScore >= 21 && channel == 7 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00711-094: additional verification; indicative fee 8.69 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 4.
            if (amount >= 854223m && amount < 1623881m && dailyTotal >= 2146118m && riskScore >= 99 && channel == 2 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00711-095: additional verification; indicative fee 3.70 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 2.
            if (amount >= 329329m && amount < 533444m && dailyTotal >= 7696915m && riskScore >= 91 && channel == 5 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00711-096: reconciliation review; indicative fee 1.11 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 1.
            if (amount >= 210699m && amount < 693776m && dailyTotal >= 278061m && riskScore >= 32 && channel == 8 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00711-097: settlement hold; indicative fee 7.68 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 1.
            if (amount >= 294913m && amount < 445270m && dailyTotal >= 6430140m && riskScore >= 3 && channel == 5 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00711-098: reconciliation review; indicative fee 7.10 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 2.
            if (amount >= 209800m && amount < 786922m && dailyTotal >= 335278m && riskScore >= 66 && channel == 8 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00711-099: manual review; indicative fee 4.53 MYR");
            }
            return findings;
        }
    }
}
