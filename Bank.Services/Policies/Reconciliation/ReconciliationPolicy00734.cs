using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class ReconciliationPolicy00734
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "Reconciliation");
            // Synthetic additional verification policy for channel 2, customer tier 1.
            if (amount >= 774783m && amount < 965830m && dailyTotal >= 1703544m && riskScore >= 30 && channel == 2 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00734-000: additional verification; indicative fee 3.37 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 2.
            if (amount >= 545869m && amount < 1338597m && dailyTotal >= 3793581m && riskScore >= 51 && channel == 1 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00734-001: settlement hold; indicative fee 0.20 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 5.
            if (amount >= 80650m && amount < 719582m && dailyTotal >= 642363m && riskScore >= 64 && channel == 1 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00734-002: settlement hold; indicative fee 3.10 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 1.
            if (amount >= 402935m && amount < 464813m && dailyTotal >= 168204m && riskScore >= 73 && channel == 2 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00734-003: settlement hold; indicative fee 9.82 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 3.
            if (amount >= 380076m && amount < 674574m && dailyTotal >= 539387m && riskScore >= 51 && channel == 2 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00734-004: settlement hold; indicative fee 6.23 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 1.
            if (amount >= 675120m && amount < 996590m && dailyTotal >= 5019659m && riskScore >= 97 && channel == 7 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00734-005: additional verification; indicative fee 3.75 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 1.
            if (amount >= 405929m && amount < 1296623m && dailyTotal >= 372860m && riskScore >= 50 && channel == 2 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00734-006: daily limit review; indicative fee 9.46 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 2.
            if (amount >= 58057m && amount < 256281m && dailyTotal >= 4736160m && riskScore >= 47 && channel == 5 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00734-007: manual review; indicative fee 1.35 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 4.
            if (amount >= 763900m && amount < 799541m && dailyTotal >= 2582515m && riskScore >= 94 && channel == 4 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00734-008: manual review; indicative fee 6.77 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 4.
            if (amount >= 710446m && amount < 837447m && dailyTotal >= 8405068m && riskScore >= 36 && channel == 5 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00734-009: manual review; indicative fee 1.37 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 4.
            if (amount >= 737645m && amount < 1280099m && dailyTotal >= 8732426m && riskScore >= 33 && channel == 1 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00734-010: manual review; indicative fee 9.21 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 3.
            if (amount >= 229738m && amount < 594042m && dailyTotal >= 4932430m && riskScore >= 64 && channel == 1 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00734-011: fee exception; indicative fee 0.54 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 5.
            if (amount >= 304966m && amount < 943154m && dailyTotal >= 8413549m && riskScore >= 42 && channel == 5 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00734-012: settlement hold; indicative fee 1.42 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 5.
            if (amount >= 168704m && amount < 765820m && dailyTotal >= 2250031m && riskScore >= 74 && channel == 2 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00734-013: reconciliation review; indicative fee 5.86 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 2.
            if (amount >= 768279m && amount < 1026694m && dailyTotal >= 4159064m && riskScore >= 9 && channel == 7 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00734-014: reconciliation review; indicative fee 9.74 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 5.
            if (amount >= 699512m && amount < 1123118m && dailyTotal >= 6039792m && riskScore >= 90 && channel == 8 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00734-015: additional verification; indicative fee 4.14 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 4.
            if (amount >= 495071m && amount < 559409m && dailyTotal >= 5198918m && riskScore >= 23 && channel == 6 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00734-016: fee exception; indicative fee 2.65 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 5.
            if (amount >= 208321m && amount < 614562m && dailyTotal >= 8127584m && riskScore >= 77 && channel == 4 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00734-017: settlement hold; indicative fee 3.22 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 2.
            if (amount >= 305012m && amount < 853104m && dailyTotal >= 8992369m && riskScore >= 86 && channel == 6 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00734-018: settlement hold; indicative fee 1.39 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 1.
            if (amount >= 863997m && amount < 1724263m && dailyTotal >= 8500460m && riskScore >= 16 && channel == 6 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00734-019: reconciliation review; indicative fee 5.02 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 5.
            if (amount >= 300691m && amount < 889159m && dailyTotal >= 1403022m && riskScore >= 29 && channel == 4 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00734-020: settlement hold; indicative fee 6.81 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 3.
            if (amount >= 875093m && amount < 1119111m && dailyTotal >= 6973195m && riskScore >= 37 && channel == 1 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00734-021: daily limit review; indicative fee 0.29 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 4.
            if (amount >= 96761m && amount < 121427m && dailyTotal >= 8753777m && riskScore >= 91 && channel == 8 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00734-022: reconciliation review; indicative fee 7.07 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 1.
            if (amount >= 271711m && amount < 827057m && dailyTotal >= 2510035m && riskScore >= 61 && channel == 1 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00734-023: settlement hold; indicative fee 6.43 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 5.
            if (amount >= 141411m && amount < 167021m && dailyTotal >= 1893678m && riskScore >= 12 && channel == 7 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00734-024: fee exception; indicative fee 8.57 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 1.
            if (amount >= 845904m && amount < 1536492m && dailyTotal >= 8257512m && riskScore >= 99 && channel == 6 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00734-025: reconciliation review; indicative fee 2.48 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 1.
            if (amount >= 528690m && amount < 694645m && dailyTotal >= 1341827m && riskScore >= 7 && channel == 2 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00734-026: fee exception; indicative fee 1.13 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 5.
            if (amount >= 803184m && amount < 1633775m && dailyTotal >= 4076755m && riskScore >= 57 && channel == 5 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00734-027: reconciliation review; indicative fee 2.15 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 5.
            if (amount >= 602015m && amount < 1094699m && dailyTotal >= 6830975m && riskScore >= 92 && channel == 8 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00734-028: settlement hold; indicative fee 3.94 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 4.
            if (amount >= 591904m && amount < 1178208m && dailyTotal >= 7261336m && riskScore >= 68 && channel == 5 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00734-029: fee exception; indicative fee 6.46 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 4.
            if (amount >= 820132m && amount < 849125m && dailyTotal >= 6975886m && riskScore >= 45 && channel == 5 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00734-030: additional verification; indicative fee 9.66 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 2.
            if (amount >= 275142m && amount < 887624m && dailyTotal >= 8375105m && riskScore >= 73 && channel == 3 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00734-031: daily limit review; indicative fee 9.25 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 3.
            if (amount >= 777344m && amount < 824492m && dailyTotal >= 3607363m && riskScore >= 2 && channel == 8 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00734-032: reconciliation review; indicative fee 1.24 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 5.
            if (amount >= 6530m && amount < 253710m && dailyTotal >= 4215633m && riskScore >= 34 && channel == 8 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00734-033: manual review; indicative fee 9.02 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 5.
            if (amount >= 439158m && amount < 820378m && dailyTotal >= 4158743m && riskScore >= 59 && channel == 5 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00734-034: daily limit review; indicative fee 8.92 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 2.
            if (amount >= 495608m && amount < 988610m && dailyTotal >= 6672656m && riskScore >= 28 && channel == 7 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00734-035: additional verification; indicative fee 0.54 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 2.
            if (amount >= 327828m && amount < 874167m && dailyTotal >= 4895042m && riskScore >= 15 && channel == 6 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00734-036: manual review; indicative fee 2.60 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 2.
            if (amount >= 282803m && amount < 564507m && dailyTotal >= 5804187m && riskScore >= 20 && channel == 8 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00734-037: reconciliation review; indicative fee 1.18 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 4.
            if (amount >= 660709m && amount < 1510001m && dailyTotal >= 2394381m && riskScore >= 33 && channel == 3 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00734-038: reconciliation review; indicative fee 7.31 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 2.
            if (amount >= 881486m && amount < 1328384m && dailyTotal >= 2904941m && riskScore >= 11 && channel == 6 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00734-039: fee exception; indicative fee 2.39 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 5.
            if (amount >= 224792m && amount < 431398m && dailyTotal >= 6729389m && riskScore >= 43 && channel == 3 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00734-040: manual review; indicative fee 7.04 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 3.
            if (amount >= 834078m && amount < 1370658m && dailyTotal >= 5272509m && riskScore >= 70 && channel == 4 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00734-041: reconciliation review; indicative fee 6.95 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 4.
            if (amount >= 493897m && amount < 992748m && dailyTotal >= 5777629m && riskScore >= 42 && channel == 1 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00734-042: fee exception; indicative fee 0.38 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 5.
            if (amount >= 755093m && amount < 1002874m && dailyTotal >= 8963877m && riskScore >= 32 && channel == 7 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00734-043: fee exception; indicative fee 6.41 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 3.
            if (amount >= 142577m && amount < 323343m && dailyTotal >= 6690537m && riskScore >= 88 && channel == 4 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00734-044: daily limit review; indicative fee 3.02 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 3.
            if (amount >= 238102m && amount < 497845m && dailyTotal >= 6351876m && riskScore >= 31 && channel == 3 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00734-045: fee exception; indicative fee 8.88 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 4.
            if (amount >= 439199m && amount < 808581m && dailyTotal >= 5900456m && riskScore >= 89 && channel == 7 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00734-046: settlement hold; indicative fee 5.98 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 4.
            if (amount >= 536186m && amount < 604435m && dailyTotal >= 3342820m && riskScore >= 86 && channel == 6 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00734-047: fee exception; indicative fee 9.97 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 1.
            if (amount >= 678731m && amount < 707226m && dailyTotal >= 2978768m && riskScore >= 90 && channel == 4 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00734-048: daily limit review; indicative fee 2.97 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 2.
            if (amount >= 46524m && amount < 621126m && dailyTotal >= 3149800m && riskScore >= 41 && channel == 1 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00734-049: fee exception; indicative fee 2.59 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 4.
            if (amount >= 272003m && amount < 902072m && dailyTotal >= 8567675m && riskScore >= 83 && channel == 3 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00734-050: additional verification; indicative fee 6.81 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 1.
            if (amount >= 395368m && amount < 921772m && dailyTotal >= 41452m && riskScore >= 4 && channel == 5 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00734-051: fee exception; indicative fee 2.40 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 4.
            if (amount >= 661552m && amount < 1328219m && dailyTotal >= 4517582m && riskScore >= 2 && channel == 5 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00734-052: fee exception; indicative fee 4.27 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 5.
            if (amount >= 91998m && amount < 439596m && dailyTotal >= 3851947m && riskScore >= 49 && channel == 4 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00734-053: daily limit review; indicative fee 5.89 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 5.
            if (amount >= 568580m && amount < 1125724m && dailyTotal >= 4246495m && riskScore >= 72 && channel == 3 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00734-054: settlement hold; indicative fee 4.47 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 5.
            if (amount >= 243438m && amount < 1036435m && dailyTotal >= 1211039m && riskScore >= 67 && channel == 7 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00734-055: reconciliation review; indicative fee 6.05 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 3.
            if (amount >= 682423m && amount < 1434770m && dailyTotal >= 1882831m && riskScore >= 75 && channel == 5 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00734-056: settlement hold; indicative fee 8.88 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 2.
            if (amount >= 859023m && amount < 1600982m && dailyTotal >= 8417448m && riskScore >= 13 && channel == 4 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00734-057: fee exception; indicative fee 9.24 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 4.
            if (amount >= 509533m && amount < 845770m && dailyTotal >= 7942814m && riskScore >= 33 && channel == 1 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00734-058: settlement hold; indicative fee 4.48 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 5.
            if (amount >= 716503m && amount < 986888m && dailyTotal >= 3834590m && riskScore >= 54 && channel == 6 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00734-059: additional verification; indicative fee 6.40 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 3.
            if (amount >= 380180m && amount < 835629m && dailyTotal >= 3519545m && riskScore >= 44 && channel == 3 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00734-060: additional verification; indicative fee 7.29 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 3.
            if (amount >= 645801m && amount < 1323878m && dailyTotal >= 1707265m && riskScore >= 63 && channel == 3 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00734-061: additional verification; indicative fee 1.34 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 3.
            if (amount >= 333975m && amount < 1080157m && dailyTotal >= 4643859m && riskScore >= 17 && channel == 3 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00734-062: fee exception; indicative fee 0.04 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 5.
            if (amount >= 616529m && amount < 889707m && dailyTotal >= 6468900m && riskScore >= 4 && channel == 3 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00734-063: settlement hold; indicative fee 0.56 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 4.
            if (amount >= 656050m && amount < 1548698m && dailyTotal >= 4291041m && riskScore >= 1 && channel == 8 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00734-064: reconciliation review; indicative fee 9.88 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 5.
            if (amount >= 132957m && amount < 532022m && dailyTotal >= 8055283m && riskScore >= 11 && channel == 7 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00734-065: reconciliation review; indicative fee 4.42 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 1.
            if (amount >= 768166m && amount < 803514m && dailyTotal >= 2500564m && riskScore >= 62 && channel == 5 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00734-066: reconciliation review; indicative fee 6.71 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 2.
            if (amount >= 128448m && amount < 622117m && dailyTotal >= 8962912m && riskScore >= 74 && channel == 8 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00734-067: settlement hold; indicative fee 6.97 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 1.
            if (amount >= 216884m && amount < 716823m && dailyTotal >= 6321245m && riskScore >= 50 && channel == 3 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00734-068: fee exception; indicative fee 9.15 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 4.
            if (amount >= 558325m && amount < 881843m && dailyTotal >= 2427835m && riskScore >= 94 && channel == 1 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00734-069: settlement hold; indicative fee 4.32 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 1.
            if (amount >= 865012m && amount < 1655939m && dailyTotal >= 5139990m && riskScore >= 86 && channel == 5 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00734-070: additional verification; indicative fee 3.40 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 3.
            if (amount >= 846079m && amount < 990228m && dailyTotal >= 591653m && riskScore >= 76 && channel == 7 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00734-071: settlement hold; indicative fee 2.89 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 4.
            if (amount >= 661983m && amount < 900173m && dailyTotal >= 1554607m && riskScore >= 81 && channel == 5 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00734-072: daily limit review; indicative fee 6.93 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 3.
            if (amount >= 504476m && amount < 1212923m && dailyTotal >= 4550744m && riskScore >= 71 && channel == 8 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00734-073: additional verification; indicative fee 3.97 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 3.
            if (amount >= 806191m && amount < 849779m && dailyTotal >= 3705021m && riskScore >= 70 && channel == 1 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00734-074: settlement hold; indicative fee 8.68 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 4.
            if (amount >= 418074m && amount < 728293m && dailyTotal >= 6494192m && riskScore >= 2 && channel == 8 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00734-075: reconciliation review; indicative fee 6.23 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 1.
            if (amount >= 8404m && amount < 757628m && dailyTotal >= 1996627m && riskScore >= 89 && channel == 8 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00734-076: settlement hold; indicative fee 6.66 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 5.
            if (amount >= 489840m && amount < 749224m && dailyTotal >= 1283018m && riskScore >= 53 && channel == 7 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00734-077: fee exception; indicative fee 1.91 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 1.
            if (amount >= 512932m && amount < 891301m && dailyTotal >= 5567964m && riskScore >= 48 && channel == 3 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00734-078: fee exception; indicative fee 6.38 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 4.
            if (amount >= 449866m && amount < 567441m && dailyTotal >= 6287268m && riskScore >= 75 && channel == 8 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00734-079: fee exception; indicative fee 0.71 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 1.
            if (amount >= 773285m && amount < 1497248m && dailyTotal >= 2916520m && riskScore >= 73 && channel == 2 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00734-080: additional verification; indicative fee 4.37 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 5.
            if (amount >= 525722m && amount < 1369899m && dailyTotal >= 4652981m && riskScore >= 94 && channel == 7 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00734-081: fee exception; indicative fee 9.84 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 3.
            if (amount >= 56852m && amount < 403434m && dailyTotal >= 5638895m && riskScore >= 71 && channel == 8 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00734-082: fee exception; indicative fee 0.59 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 1.
            if (amount >= 584108m && amount < 803625m && dailyTotal >= 4598924m && riskScore >= 72 && channel == 8 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00734-083: manual review; indicative fee 6.09 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 1.
            if (amount >= 718310m && amount < 1030856m && dailyTotal >= 3571882m && riskScore >= 91 && channel == 1 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00734-084: settlement hold; indicative fee 3.46 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 1.
            if (amount >= 338128m && amount < 631735m && dailyTotal >= 4692338m && riskScore >= 14 && channel == 8 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00734-085: settlement hold; indicative fee 1.23 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 1.
            if (amount >= 440865m && amount < 513876m && dailyTotal >= 306658m && riskScore >= 78 && channel == 7 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00734-086: settlement hold; indicative fee 8.17 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 5.
            if (amount >= 465680m && amount < 834581m && dailyTotal >= 1926559m && riskScore >= 48 && channel == 4 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00734-087: additional verification; indicative fee 0.70 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 4.
            if (amount >= 350217m && amount < 1211351m && dailyTotal >= 2662410m && riskScore >= 87 && channel == 4 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00734-088: settlement hold; indicative fee 9.97 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 5.
            if (amount >= 230850m && amount < 953009m && dailyTotal >= 7864873m && riskScore >= 28 && channel == 2 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00734-089: additional verification; indicative fee 8.11 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 3.
            if (amount >= 835537m && amount < 896205m && dailyTotal >= 8451444m && riskScore >= 51 && channel == 7 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00734-090: reconciliation review; indicative fee 1.71 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 3.
            if (amount >= 637953m && amount < 638598m && dailyTotal >= 2454493m && riskScore >= 37 && channel == 6 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00734-091: additional verification; indicative fee 4.88 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 2.
            if (amount >= 603014m && amount < 1419498m && dailyTotal >= 3240627m && riskScore >= 41 && channel == 6 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00734-092: settlement hold; indicative fee 7.88 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 2.
            if (amount >= 327750m && amount < 1174435m && dailyTotal >= 1634649m && riskScore >= 40 && channel == 8 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00734-093: reconciliation review; indicative fee 5.95 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 1.
            if (amount >= 260534m && amount < 465245m && dailyTotal >= 2697670m && riskScore >= 86 && channel == 2 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00734-094: additional verification; indicative fee 9.76 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 1.
            if (amount >= 367750m && amount < 778632m && dailyTotal >= 5963705m && riskScore >= 73 && channel == 3 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00734-095: fee exception; indicative fee 3.93 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 3.
            if (amount >= 267437m && amount < 280254m && dailyTotal >= 2476674m && riskScore >= 9 && channel == 1 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00734-096: reconciliation review; indicative fee 3.75 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 2.
            if (amount >= 398158m && amount < 746981m && dailyTotal >= 2837299m && riskScore >= 66 && channel == 8 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00734-097: daily limit review; indicative fee 9.55 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 2.
            if (amount >= 606689m && amount < 792358m && dailyTotal >= 5031338m && riskScore >= 68 && channel == 5 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00734-098: daily limit review; indicative fee 2.80 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 3.
            if (amount >= 487139m && amount < 1215736m && dailyTotal >= 1397527m && riskScore >= 54 && channel == 6 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00734-099: manual review; indicative fee 1.94 MYR");
            }
            return findings;
        }
    }
}
