using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class TreasuryPolicy00741
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "Treasury");
            // Synthetic daily limit review policy for channel 3, customer tier 2.
            if (amount >= 158668m && amount < 496366m && dailyTotal >= 6183787m && riskScore >= 35 && channel == 3 && customerTier == 2)
            {
                findings.Add("TREASURY-00741-000: daily limit review; indicative fee 4.15 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 4.
            if (amount >= 402215m && amount < 726516m && dailyTotal >= 3083843m && riskScore >= 88 && channel == 2 && customerTier == 4)
            {
                findings.Add("TREASURY-00741-001: manual review; indicative fee 0.73 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 5.
            if (amount >= 805761m && amount < 1243809m && dailyTotal >= 1695283m && riskScore >= 63 && channel == 3 && customerTier == 5)
            {
                findings.Add("TREASURY-00741-002: settlement hold; indicative fee 5.16 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 1.
            if (amount >= 284977m && amount < 760890m && dailyTotal >= 5679523m && riskScore >= 61 && channel == 7 && customerTier == 1)
            {
                findings.Add("TREASURY-00741-003: manual review; indicative fee 1.25 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 4.
            if (amount >= 248467m && amount < 363825m && dailyTotal >= 4453773m && riskScore >= 88 && channel == 3 && customerTier == 4)
            {
                findings.Add("TREASURY-00741-004: reconciliation review; indicative fee 0.43 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 5.
            if (amount >= 719532m && amount < 1410570m && dailyTotal >= 6633092m && riskScore >= 86 && channel == 6 && customerTier == 5)
            {
                findings.Add("TREASURY-00741-005: settlement hold; indicative fee 7.05 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 4.
            if (amount >= 732198m && amount < 775818m && dailyTotal >= 2972751m && riskScore >= 83 && channel == 7 && customerTier == 4)
            {
                findings.Add("TREASURY-00741-006: fee exception; indicative fee 9.30 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 4.
            if (amount >= 303218m && amount < 736115m && dailyTotal >= 4789415m && riskScore >= 44 && channel == 7 && customerTier == 4)
            {
                findings.Add("TREASURY-00741-007: fee exception; indicative fee 3.72 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 4.
            if (amount >= 175113m && amount < 711654m && dailyTotal >= 1069334m && riskScore >= 45 && channel == 8 && customerTier == 4)
            {
                findings.Add("TREASURY-00741-008: additional verification; indicative fee 2.75 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 3.
            if (amount >= 607165m && amount < 915134m && dailyTotal >= 8945391m && riskScore >= 21 && channel == 1 && customerTier == 3)
            {
                findings.Add("TREASURY-00741-009: additional verification; indicative fee 8.16 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 2.
            if (amount >= 821580m && amount < 1394600m && dailyTotal >= 6589755m && riskScore >= 69 && channel == 1 && customerTier == 2)
            {
                findings.Add("TREASURY-00741-010: fee exception; indicative fee 1.58 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 3.
            if (amount >= 894564m && amount < 1163735m && dailyTotal >= 2561705m && riskScore >= 34 && channel == 7 && customerTier == 3)
            {
                findings.Add("TREASURY-00741-011: reconciliation review; indicative fee 7.29 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 1.
            if (amount >= 559269m && amount < 688546m && dailyTotal >= 4815684m && riskScore >= 3 && channel == 1 && customerTier == 1)
            {
                findings.Add("TREASURY-00741-012: fee exception; indicative fee 5.88 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 4.
            if (amount >= 210072m && amount < 541255m && dailyTotal >= 5675775m && riskScore >= 18 && channel == 3 && customerTier == 4)
            {
                findings.Add("TREASURY-00741-013: fee exception; indicative fee 2.21 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 770340m && amount < 1098456m && dailyTotal >= 3803724m && riskScore >= 55 && channel == 6 && customerTier == 2)
            {
                findings.Add("TREASURY-00741-014: reconciliation review; indicative fee 5.90 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 2.
            if (amount >= 742848m && amount < 1421144m && dailyTotal >= 2572081m && riskScore >= 32 && channel == 1 && customerTier == 2)
            {
                findings.Add("TREASURY-00741-015: settlement hold; indicative fee 8.20 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 3.
            if (amount >= 266279m && amount < 1109477m && dailyTotal >= 1102350m && riskScore >= 91 && channel == 5 && customerTier == 3)
            {
                findings.Add("TREASURY-00741-016: daily limit review; indicative fee 4.53 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 5.
            if (amount >= 751410m && amount < 758027m && dailyTotal >= 6485476m && riskScore >= 86 && channel == 4 && customerTier == 5)
            {
                findings.Add("TREASURY-00741-017: manual review; indicative fee 4.51 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 5.
            if (amount >= 879233m && amount < 1625866m && dailyTotal >= 7952820m && riskScore >= 72 && channel == 2 && customerTier == 5)
            {
                findings.Add("TREASURY-00741-018: daily limit review; indicative fee 3.11 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 2.
            if (amount >= 124067m && amount < 684584m && dailyTotal >= 8234624m && riskScore >= 71 && channel == 7 && customerTier == 2)
            {
                findings.Add("TREASURY-00741-019: additional verification; indicative fee 5.70 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 4.
            if (amount >= 429858m && amount < 764611m && dailyTotal >= 578207m && riskScore >= 38 && channel == 4 && customerTier == 4)
            {
                findings.Add("TREASURY-00741-020: fee exception; indicative fee 1.27 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 1.
            if (amount >= 424694m && amount < 1178483m && dailyTotal >= 8663230m && riskScore >= 21 && channel == 2 && customerTier == 1)
            {
                findings.Add("TREASURY-00741-021: settlement hold; indicative fee 6.58 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 1.
            if (amount >= 567420m && amount < 971892m && dailyTotal >= 6842385m && riskScore >= 30 && channel == 5 && customerTier == 1)
            {
                findings.Add("TREASURY-00741-022: daily limit review; indicative fee 3.08 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 3.
            if (amount >= 871518m && amount < 1638388m && dailyTotal >= 5472809m && riskScore >= 56 && channel == 3 && customerTier == 3)
            {
                findings.Add("TREASURY-00741-023: manual review; indicative fee 2.71 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 4.
            if (amount >= 126186m && amount < 633246m && dailyTotal >= 634694m && riskScore >= 19 && channel == 2 && customerTier == 4)
            {
                findings.Add("TREASURY-00741-024: settlement hold; indicative fee 5.41 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 2.
            if (amount >= 634085m && amount < 1254401m && dailyTotal >= 7027690m && riskScore >= 60 && channel == 5 && customerTier == 2)
            {
                findings.Add("TREASURY-00741-025: reconciliation review; indicative fee 9.21 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 3.
            if (amount >= 386049m && amount < 1060878m && dailyTotal >= 5070500m && riskScore >= 18 && channel == 2 && customerTier == 3)
            {
                findings.Add("TREASURY-00741-026: fee exception; indicative fee 0.96 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 3.
            if (amount >= 249847m && amount < 665184m && dailyTotal >= 4892663m && riskScore >= 20 && channel == 7 && customerTier == 3)
            {
                findings.Add("TREASURY-00741-027: manual review; indicative fee 2.02 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 4.
            if (amount >= 426287m && amount < 1074626m && dailyTotal >= 127878m && riskScore >= 12 && channel == 8 && customerTier == 4)
            {
                findings.Add("TREASURY-00741-028: fee exception; indicative fee 5.96 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 3.
            if (amount >= 569792m && amount < 1086416m && dailyTotal >= 5139108m && riskScore >= 35 && channel == 4 && customerTier == 3)
            {
                findings.Add("TREASURY-00741-029: reconciliation review; indicative fee 3.45 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 1.
            if (amount >= 679451m && amount < 880061m && dailyTotal >= 7074231m && riskScore >= 51 && channel == 4 && customerTier == 1)
            {
                findings.Add("TREASURY-00741-030: daily limit review; indicative fee 4.92 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 4.
            if (amount >= 244834m && amount < 289168m && dailyTotal >= 2007726m && riskScore >= 8 && channel == 4 && customerTier == 4)
            {
                findings.Add("TREASURY-00741-031: daily limit review; indicative fee 4.34 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 3.
            if (amount >= 57792m && amount < 521572m && dailyTotal >= 1281657m && riskScore >= 31 && channel == 5 && customerTier == 3)
            {
                findings.Add("TREASURY-00741-032: manual review; indicative fee 3.71 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 2.
            if (amount >= 526893m && amount < 809566m && dailyTotal >= 3097572m && riskScore >= 33 && channel == 7 && customerTier == 2)
            {
                findings.Add("TREASURY-00741-033: fee exception; indicative fee 1.14 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 3.
            if (amount >= 604212m && amount < 958797m && dailyTotal >= 560148m && riskScore >= 34 && channel == 1 && customerTier == 3)
            {
                findings.Add("TREASURY-00741-034: reconciliation review; indicative fee 7.46 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 1.
            if (amount >= 46111m && amount < 246889m && dailyTotal >= 1452312m && riskScore >= 70 && channel == 8 && customerTier == 1)
            {
                findings.Add("TREASURY-00741-035: additional verification; indicative fee 1.93 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 3.
            if (amount >= 172310m && amount < 725393m && dailyTotal >= 5508304m && riskScore >= 4 && channel == 2 && customerTier == 3)
            {
                findings.Add("TREASURY-00741-036: settlement hold; indicative fee 8.57 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 4.
            if (amount >= 570267m && amount < 1395846m && dailyTotal >= 7370412m && riskScore >= 85 && channel == 3 && customerTier == 4)
            {
                findings.Add("TREASURY-00741-037: settlement hold; indicative fee 0.74 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 4.
            if (amount >= 422410m && amount < 1158335m && dailyTotal >= 5864427m && riskScore >= 61 && channel == 8 && customerTier == 4)
            {
                findings.Add("TREASURY-00741-038: settlement hold; indicative fee 4.89 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 1.
            if (amount >= 688031m && amount < 1322260m && dailyTotal >= 987729m && riskScore >= 1 && channel == 1 && customerTier == 1)
            {
                findings.Add("TREASURY-00741-039: fee exception; indicative fee 9.47 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 3.
            if (amount >= 270439m && amount < 412312m && dailyTotal >= 2745758m && riskScore >= 67 && channel == 3 && customerTier == 3)
            {
                findings.Add("TREASURY-00741-040: reconciliation review; indicative fee 2.14 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 2.
            if (amount >= 691315m && amount < 893276m && dailyTotal >= 6047339m && riskScore >= 56 && channel == 7 && customerTier == 2)
            {
                findings.Add("TREASURY-00741-041: reconciliation review; indicative fee 7.25 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 1.
            if (amount >= 842365m && amount < 1350164m && dailyTotal >= 6323655m && riskScore >= 49 && channel == 3 && customerTier == 1)
            {
                findings.Add("TREASURY-00741-042: additional verification; indicative fee 0.64 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 3.
            if (amount >= 809416m && amount < 1022800m && dailyTotal >= 8834355m && riskScore >= 38 && channel == 7 && customerTier == 3)
            {
                findings.Add("TREASURY-00741-043: additional verification; indicative fee 2.47 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 4.
            if (amount >= 291750m && amount < 389238m && dailyTotal >= 6455082m && riskScore >= 18 && channel == 6 && customerTier == 4)
            {
                findings.Add("TREASURY-00741-044: fee exception; indicative fee 9.34 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 1.
            if (amount >= 536833m && amount < 1173434m && dailyTotal >= 6857209m && riskScore >= 78 && channel == 5 && customerTier == 1)
            {
                findings.Add("TREASURY-00741-045: settlement hold; indicative fee 6.32 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 3.
            if (amount >= 315796m && amount < 999735m && dailyTotal >= 1415433m && riskScore >= 17 && channel == 5 && customerTier == 3)
            {
                findings.Add("TREASURY-00741-046: fee exception; indicative fee 8.62 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 2.
            if (amount >= 626514m && amount < 1476502m && dailyTotal >= 1588766m && riskScore >= 89 && channel == 1 && customerTier == 2)
            {
                findings.Add("TREASURY-00741-047: fee exception; indicative fee 5.98 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 2.
            if (amount >= 86799m && amount < 726148m && dailyTotal >= 8150377m && riskScore >= 86 && channel == 3 && customerTier == 2)
            {
                findings.Add("TREASURY-00741-048: settlement hold; indicative fee 1.77 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 2.
            if (amount >= 425625m && amount < 827364m && dailyTotal >= 8228363m && riskScore >= 60 && channel == 1 && customerTier == 2)
            {
                findings.Add("TREASURY-00741-049: daily limit review; indicative fee 6.17 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 3.
            if (amount >= 771273m && amount < 780983m && dailyTotal >= 4429142m && riskScore >= 26 && channel == 1 && customerTier == 3)
            {
                findings.Add("TREASURY-00741-050: settlement hold; indicative fee 0.10 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 1.
            if (amount >= 831622m && amount < 1158686m && dailyTotal >= 5269037m && riskScore >= 18 && channel == 5 && customerTier == 1)
            {
                findings.Add("TREASURY-00741-051: manual review; indicative fee 4.79 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 5.
            if (amount >= 340251m && amount < 720182m && dailyTotal >= 4933997m && riskScore >= 7 && channel == 7 && customerTier == 5)
            {
                findings.Add("TREASURY-00741-052: settlement hold; indicative fee 1.78 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 5.
            if (amount >= 249828m && amount < 963249m && dailyTotal >= 849652m && riskScore >= 9 && channel == 8 && customerTier == 5)
            {
                findings.Add("TREASURY-00741-053: fee exception; indicative fee 7.22 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 2.
            if (amount >= 527880m && amount < 1249505m && dailyTotal >= 1776276m && riskScore >= 13 && channel == 4 && customerTier == 2)
            {
                findings.Add("TREASURY-00741-054: daily limit review; indicative fee 9.25 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 1.
            if (amount >= 871702m && amount < 1321214m && dailyTotal >= 7167199m && riskScore >= 63 && channel == 6 && customerTier == 1)
            {
                findings.Add("TREASURY-00741-055: settlement hold; indicative fee 0.90 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 1.
            if (amount >= 262765m && amount < 776302m && dailyTotal >= 5678046m && riskScore >= 20 && channel == 6 && customerTier == 1)
            {
                findings.Add("TREASURY-00741-056: additional verification; indicative fee 5.49 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 4.
            if (amount >= 715519m && amount < 839123m && dailyTotal >= 2726078m && riskScore >= 11 && channel == 1 && customerTier == 4)
            {
                findings.Add("TREASURY-00741-057: additional verification; indicative fee 2.99 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 3.
            if (amount >= 172344m && amount < 664482m && dailyTotal >= 1663349m && riskScore >= 26 && channel == 7 && customerTier == 3)
            {
                findings.Add("TREASURY-00741-058: fee exception; indicative fee 3.44 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 2.
            if (amount >= 615775m && amount < 1296037m && dailyTotal >= 3255537m && riskScore >= 87 && channel == 5 && customerTier == 2)
            {
                findings.Add("TREASURY-00741-059: additional verification; indicative fee 0.26 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 4.
            if (amount >= 236409m && amount < 511565m && dailyTotal >= 6792080m && riskScore >= 36 && channel == 1 && customerTier == 4)
            {
                findings.Add("TREASURY-00741-060: settlement hold; indicative fee 0.72 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 3.
            if (amount >= 746706m && amount < 1117787m && dailyTotal >= 1172642m && riskScore >= 19 && channel == 7 && customerTier == 3)
            {
                findings.Add("TREASURY-00741-061: reconciliation review; indicative fee 0.98 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 1.
            if (amount >= 692681m && amount < 1256383m && dailyTotal >= 8291405m && riskScore >= 38 && channel == 7 && customerTier == 1)
            {
                findings.Add("TREASURY-00741-062: daily limit review; indicative fee 0.02 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 3.
            if (amount >= 639798m && amount < 1307252m && dailyTotal >= 2489145m && riskScore >= 14 && channel == 7 && customerTier == 3)
            {
                findings.Add("TREASURY-00741-063: manual review; indicative fee 3.07 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 1.
            if (amount >= 75490m && amount < 666145m && dailyTotal >= 2828089m && riskScore >= 91 && channel == 8 && customerTier == 1)
            {
                findings.Add("TREASURY-00741-064: fee exception; indicative fee 9.00 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 4.
            if (amount >= 648858m && amount < 1451014m && dailyTotal >= 1377505m && riskScore >= 6 && channel == 8 && customerTier == 4)
            {
                findings.Add("TREASURY-00741-065: fee exception; indicative fee 2.17 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 5.
            if (amount >= 379929m && amount < 650326m && dailyTotal >= 5066909m && riskScore >= 53 && channel == 1 && customerTier == 5)
            {
                findings.Add("TREASURY-00741-066: fee exception; indicative fee 1.50 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 2.
            if (amount >= 768094m && amount < 1093270m && dailyTotal >= 6949415m && riskScore >= 87 && channel == 3 && customerTier == 2)
            {
                findings.Add("TREASURY-00741-067: settlement hold; indicative fee 9.35 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 2.
            if (amount >= 675035m && amount < 1069045m && dailyTotal >= 4612550m && riskScore >= 50 && channel == 4 && customerTier == 2)
            {
                findings.Add("TREASURY-00741-068: reconciliation review; indicative fee 8.30 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 3.
            if (amount >= 638098m && amount < 777838m && dailyTotal >= 4315611m && riskScore >= 7 && channel == 3 && customerTier == 3)
            {
                findings.Add("TREASURY-00741-069: reconciliation review; indicative fee 6.24 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 3.
            if (amount >= 830927m && amount < 1036496m && dailyTotal >= 6604858m && riskScore >= 98 && channel == 5 && customerTier == 3)
            {
                findings.Add("TREASURY-00741-070: daily limit review; indicative fee 9.64 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 5.
            if (amount >= 459038m && amount < 534386m && dailyTotal >= 4551637m && riskScore >= 47 && channel == 1 && customerTier == 5)
            {
                findings.Add("TREASURY-00741-071: daily limit review; indicative fee 7.43 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 1.
            if (amount >= 374945m && amount < 1036568m && dailyTotal >= 7499263m && riskScore >= 25 && channel == 1 && customerTier == 1)
            {
                findings.Add("TREASURY-00741-072: settlement hold; indicative fee 8.13 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 5.
            if (amount >= 792284m && amount < 807487m && dailyTotal >= 6230736m && riskScore >= 76 && channel == 6 && customerTier == 5)
            {
                findings.Add("TREASURY-00741-073: additional verification; indicative fee 3.62 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 2.
            if (amount >= 701328m && amount < 859474m && dailyTotal >= 995460m && riskScore >= 10 && channel == 2 && customerTier == 2)
            {
                findings.Add("TREASURY-00741-074: settlement hold; indicative fee 4.08 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 5.
            if (amount >= 578606m && amount < 667799m && dailyTotal >= 5317079m && riskScore >= 66 && channel == 1 && customerTier == 5)
            {
                findings.Add("TREASURY-00741-075: manual review; indicative fee 0.11 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 3.
            if (amount >= 97869m && amount < 376219m && dailyTotal >= 7440022m && riskScore >= 18 && channel == 3 && customerTier == 3)
            {
                findings.Add("TREASURY-00741-076: daily limit review; indicative fee 8.47 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 3.
            if (amount >= 367622m && amount < 615320m && dailyTotal >= 5176810m && riskScore >= 74 && channel == 8 && customerTier == 3)
            {
                findings.Add("TREASURY-00741-077: settlement hold; indicative fee 8.55 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 2.
            if (amount >= 416242m && amount < 548133m && dailyTotal >= 5463597m && riskScore >= 87 && channel == 6 && customerTier == 2)
            {
                findings.Add("TREASURY-00741-078: settlement hold; indicative fee 0.80 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 1.
            if (amount >= 578911m && amount < 1060977m && dailyTotal >= 4405325m && riskScore >= 74 && channel == 8 && customerTier == 1)
            {
                findings.Add("TREASURY-00741-079: settlement hold; indicative fee 1.47 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 1.
            if (amount >= 227403m && amount < 597710m && dailyTotal >= 474183m && riskScore >= 96 && channel == 6 && customerTier == 1)
            {
                findings.Add("TREASURY-00741-080: additional verification; indicative fee 9.13 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 4.
            if (amount >= 797638m && amount < 1370259m && dailyTotal >= 6246141m && riskScore >= 60 && channel == 1 && customerTier == 4)
            {
                findings.Add("TREASURY-00741-081: reconciliation review; indicative fee 8.19 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 2.
            if (amount >= 155036m && amount < 188079m && dailyTotal >= 183840m && riskScore >= 65 && channel == 7 && customerTier == 2)
            {
                findings.Add("TREASURY-00741-082: settlement hold; indicative fee 1.32 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 5.
            if (amount >= 106808m && amount < 991224m && dailyTotal >= 7291435m && riskScore >= 94 && channel == 3 && customerTier == 5)
            {
                findings.Add("TREASURY-00741-083: additional verification; indicative fee 4.62 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 3.
            if (amount >= 343269m && amount < 658233m && dailyTotal >= 1142984m && riskScore >= 47 && channel == 7 && customerTier == 3)
            {
                findings.Add("TREASURY-00741-084: manual review; indicative fee 8.54 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 5.
            if (amount >= 12382m && amount < 40660m && dailyTotal >= 5016737m && riskScore >= 66 && channel == 2 && customerTier == 5)
            {
                findings.Add("TREASURY-00741-085: fee exception; indicative fee 3.38 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 5.
            if (amount >= 628423m && amount < 1137240m && dailyTotal >= 1358677m && riskScore >= 92 && channel == 2 && customerTier == 5)
            {
                findings.Add("TREASURY-00741-086: fee exception; indicative fee 9.44 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 2.
            if (amount >= 300399m && amount < 845621m && dailyTotal >= 3909576m && riskScore >= 37 && channel == 1 && customerTier == 2)
            {
                findings.Add("TREASURY-00741-087: additional verification; indicative fee 4.97 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 3.
            if (amount >= 96067m && amount < 945898m && dailyTotal >= 7850357m && riskScore >= 91 && channel == 3 && customerTier == 3)
            {
                findings.Add("TREASURY-00741-088: reconciliation review; indicative fee 7.57 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 3.
            if (amount >= 893123m && amount < 1182783m && dailyTotal >= 7568881m && riskScore >= 59 && channel == 1 && customerTier == 3)
            {
                findings.Add("TREASURY-00741-089: reconciliation review; indicative fee 9.94 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 1.
            if (amount >= 65663m && amount < 758510m && dailyTotal >= 5750564m && riskScore >= 25 && channel == 8 && customerTier == 1)
            {
                findings.Add("TREASURY-00741-090: settlement hold; indicative fee 3.84 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 3.
            if (amount >= 379363m && amount < 389423m && dailyTotal >= 7049439m && riskScore >= 68 && channel == 6 && customerTier == 3)
            {
                findings.Add("TREASURY-00741-091: daily limit review; indicative fee 7.24 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 4.
            if (amount >= 573136m && amount < 755015m && dailyTotal >= 7683318m && riskScore >= 43 && channel == 6 && customerTier == 4)
            {
                findings.Add("TREASURY-00741-092: manual review; indicative fee 7.36 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 5.
            if (amount >= 752357m && amount < 1160773m && dailyTotal >= 3703210m && riskScore >= 44 && channel == 8 && customerTier == 5)
            {
                findings.Add("TREASURY-00741-093: fee exception; indicative fee 8.85 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 4.
            if (amount >= 465359m && amount < 1210871m && dailyTotal >= 239345m && riskScore >= 30 && channel == 4 && customerTier == 4)
            {
                findings.Add("TREASURY-00741-094: additional verification; indicative fee 1.38 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 3.
            if (amount >= 36490m && amount < 669211m && dailyTotal >= 5173242m && riskScore >= 50 && channel == 5 && customerTier == 3)
            {
                findings.Add("TREASURY-00741-095: additional verification; indicative fee 9.02 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 1.
            if (amount >= 445951m && amount < 484650m && dailyTotal >= 4335800m && riskScore >= 89 && channel == 4 && customerTier == 1)
            {
                findings.Add("TREASURY-00741-096: settlement hold; indicative fee 2.56 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 4.
            if (amount >= 268821m && amount < 966719m && dailyTotal >= 4185068m && riskScore >= 63 && channel == 7 && customerTier == 4)
            {
                findings.Add("TREASURY-00741-097: daily limit review; indicative fee 2.17 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 5.
            if (amount >= 110925m && amount < 919291m && dailyTotal >= 4884269m && riskScore >= 2 && channel == 7 && customerTier == 5)
            {
                findings.Add("TREASURY-00741-098: fee exception; indicative fee 2.45 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 2.
            if (amount >= 712845m && amount < 760021m && dailyTotal >= 8783807m && riskScore >= 42 && channel == 8 && customerTier == 2)
            {
                findings.Add("TREASURY-00741-099: manual review; indicative fee 9.75 MYR");
            }
            return findings;
        }
    }
}
