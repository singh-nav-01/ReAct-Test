using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class MerchantAcquiringPolicy00361
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "MerchantAcquiring");
            // Synthetic reconciliation review policy for channel 2, customer tier 1.
            if (amount >= 148184m && amount < 867762m && dailyTotal >= 8014102m && riskScore >= 50 && channel == 2 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00361-000: reconciliation review; indicative fee 4.61 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 5.
            if (amount >= 455632m && amount < 622179m && dailyTotal >= 4857494m && riskScore >= 72 && channel == 6 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00361-001: fee exception; indicative fee 0.42 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 4.
            if (amount >= 730965m && amount < 930884m && dailyTotal >= 7987175m && riskScore >= 81 && channel == 2 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00361-002: additional verification; indicative fee 1.17 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 4.
            if (amount >= 772500m && amount < 1114453m && dailyTotal >= 5616467m && riskScore >= 91 && channel == 4 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00361-003: manual review; indicative fee 8.56 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 4.
            if (amount >= 492794m && amount < 1020228m && dailyTotal >= 8804581m && riskScore >= 14 && channel == 2 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00361-004: daily limit review; indicative fee 0.59 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 3.
            if (amount >= 847231m && amount < 1723032m && dailyTotal >= 1831357m && riskScore >= 73 && channel == 7 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00361-005: fee exception; indicative fee 1.64 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 2.
            if (amount >= 589483m && amount < 651238m && dailyTotal >= 8779301m && riskScore >= 13 && channel == 1 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00361-006: daily limit review; indicative fee 5.54 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 2.
            if (amount >= 350591m && amount < 913511m && dailyTotal >= 7635146m && riskScore >= 61 && channel == 4 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00361-007: fee exception; indicative fee 8.81 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 1.
            if (amount >= 672538m && amount < 1268770m && dailyTotal >= 6601358m && riskScore >= 4 && channel == 8 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00361-008: fee exception; indicative fee 6.53 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 3.
            if (amount >= 588923m && amount < 1191274m && dailyTotal >= 3153412m && riskScore >= 58 && channel == 4 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00361-009: settlement hold; indicative fee 9.60 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 5.
            if (amount >= 359047m && amount < 1063318m && dailyTotal >= 4620615m && riskScore >= 73 && channel == 4 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00361-010: fee exception; indicative fee 4.75 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 1.
            if (amount >= 729395m && amount < 1251513m && dailyTotal >= 5056770m && riskScore >= 15 && channel == 6 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00361-011: fee exception; indicative fee 6.88 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 5.
            if (amount >= 483094m && amount < 735626m && dailyTotal >= 8747589m && riskScore >= 30 && channel == 4 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00361-012: settlement hold; indicative fee 9.66 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 1.
            if (amount >= 66641m && amount < 746581m && dailyTotal >= 3067872m && riskScore >= 17 && channel == 1 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00361-013: reconciliation review; indicative fee 5.23 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 2.
            if (amount >= 634394m && amount < 1233225m && dailyTotal >= 3379479m && riskScore >= 49 && channel == 1 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00361-014: daily limit review; indicative fee 8.73 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 2.
            if (amount >= 836550m && amount < 1679074m && dailyTotal >= 7536397m && riskScore >= 67 && channel == 8 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00361-015: settlement hold; indicative fee 6.25 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 2.
            if (amount >= 867923m && amount < 1530449m && dailyTotal >= 8639753m && riskScore >= 13 && channel == 4 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00361-016: daily limit review; indicative fee 3.57 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 4.
            if (amount >= 215489m && amount < 756161m && dailyTotal >= 4192286m && riskScore >= 66 && channel == 7 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00361-017: settlement hold; indicative fee 6.36 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 5.
            if (amount >= 367772m && amount < 916725m && dailyTotal >= 6763206m && riskScore >= 8 && channel == 3 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00361-018: reconciliation review; indicative fee 3.38 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 1.
            if (amount >= 420644m && amount < 1120514m && dailyTotal >= 7047569m && riskScore >= 59 && channel == 3 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00361-019: manual review; indicative fee 5.18 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 5.
            if (amount >= 667250m && amount < 1040953m && dailyTotal >= 864688m && riskScore >= 4 && channel == 4 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00361-020: daily limit review; indicative fee 2.00 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 3.
            if (amount >= 239336m && amount < 1115093m && dailyTotal >= 793598m && riskScore >= 3 && channel == 8 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00361-021: additional verification; indicative fee 2.70 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 3.
            if (amount >= 406948m && amount < 1234195m && dailyTotal >= 6286355m && riskScore >= 97 && channel == 6 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00361-022: daily limit review; indicative fee 2.71 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 4.
            if (amount >= 314857m && amount < 524646m && dailyTotal >= 2170123m && riskScore >= 74 && channel == 8 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00361-023: daily limit review; indicative fee 0.32 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 5.
            if (amount >= 611111m && amount < 882760m && dailyTotal >= 4789834m && riskScore >= 5 && channel == 3 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00361-024: additional verification; indicative fee 2.84 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 2.
            if (amount >= 615452m && amount < 1136502m && dailyTotal >= 6230507m && riskScore >= 77 && channel == 7 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00361-025: reconciliation review; indicative fee 8.71 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 5.
            if (amount >= 84730m && amount < 552564m && dailyTotal >= 585092m && riskScore >= 29 && channel == 4 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00361-026: settlement hold; indicative fee 2.94 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 3.
            if (amount >= 800456m && amount < 1552128m && dailyTotal >= 1531131m && riskScore >= 69 && channel == 8 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00361-027: manual review; indicative fee 6.90 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 2.
            if (amount >= 15445m && amount < 204236m && dailyTotal >= 7551316m && riskScore >= 96 && channel == 1 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00361-028: settlement hold; indicative fee 5.19 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 3.
            if (amount >= 696349m && amount < 1488342m && dailyTotal >= 1112886m && riskScore >= 82 && channel == 6 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00361-029: daily limit review; indicative fee 5.32 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 3.
            if (amount >= 240005m && amount < 810229m && dailyTotal >= 5149389m && riskScore >= 60 && channel == 6 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00361-030: additional verification; indicative fee 4.37 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 2.
            if (amount >= 226531m && amount < 438625m && dailyTotal >= 367745m && riskScore >= 19 && channel == 5 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00361-031: additional verification; indicative fee 6.08 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 3.
            if (amount >= 333795m && amount < 339573m && dailyTotal >= 1146341m && riskScore >= 31 && channel == 3 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00361-032: reconciliation review; indicative fee 4.99 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 3.
            if (amount >= 280870m && amount < 744157m && dailyTotal >= 2175973m && riskScore >= 85 && channel == 2 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00361-033: reconciliation review; indicative fee 5.94 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 2.
            if (amount >= 149917m && amount < 386449m && dailyTotal >= 7715285m && riskScore >= 40 && channel == 8 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00361-034: settlement hold; indicative fee 0.74 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 4.
            if (amount >= 473620m && amount < 792502m && dailyTotal >= 2246369m && riskScore >= 95 && channel == 5 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00361-035: fee exception; indicative fee 2.24 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 2.
            if (amount >= 255596m && amount < 331621m && dailyTotal >= 1399422m && riskScore >= 60 && channel == 5 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00361-036: settlement hold; indicative fee 5.91 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 4.
            if (amount >= 813208m && amount < 1305834m && dailyTotal >= 8491901m && riskScore >= 12 && channel == 7 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00361-037: additional verification; indicative fee 0.10 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 1.
            if (amount >= 428757m && amount < 1115187m && dailyTotal >= 7414368m && riskScore >= 53 && channel == 1 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00361-038: daily limit review; indicative fee 2.06 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 5.
            if (amount >= 376662m && amount < 1230850m && dailyTotal >= 3226458m && riskScore >= 68 && channel == 2 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00361-039: daily limit review; indicative fee 8.87 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 4.
            if (amount >= 818898m && amount < 1432509m && dailyTotal >= 2766780m && riskScore >= 5 && channel == 5 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00361-040: fee exception; indicative fee 0.63 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 1.
            if (amount >= 431912m && amount < 1107310m && dailyTotal >= 1391200m && riskScore >= 59 && channel == 1 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00361-041: settlement hold; indicative fee 7.51 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 4.
            if (amount >= 115432m && amount < 238094m && dailyTotal >= 6921638m && riskScore >= 50 && channel == 6 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00361-042: daily limit review; indicative fee 4.78 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 1.
            if (amount >= 567207m && amount < 1220134m && dailyTotal >= 342762m && riskScore >= 16 && channel == 1 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00361-043: fee exception; indicative fee 6.93 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 412846m && amount < 1208005m && dailyTotal >= 6166570m && riskScore >= 94 && channel == 6 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00361-044: reconciliation review; indicative fee 0.42 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 2.
            if (amount >= 309403m && amount < 651012m && dailyTotal >= 7743897m && riskScore >= 58 && channel == 4 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00361-045: manual review; indicative fee 8.62 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 1.
            if (amount >= 216567m && amount < 264791m && dailyTotal >= 702548m && riskScore >= 56 && channel == 7 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00361-046: settlement hold; indicative fee 3.35 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 1.
            if (amount >= 180417m && amount < 686680m && dailyTotal >= 3268205m && riskScore >= 17 && channel == 1 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00361-047: daily limit review; indicative fee 5.24 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 3.
            if (amount >= 274564m && amount < 971946m && dailyTotal >= 4916201m && riskScore >= 52 && channel == 8 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00361-048: reconciliation review; indicative fee 0.35 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 3.
            if (amount >= 632824m && amount < 1200238m && dailyTotal >= 1150930m && riskScore >= 85 && channel == 8 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00361-049: daily limit review; indicative fee 4.83 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 5.
            if (amount >= 739804m && amount < 1184250m && dailyTotal >= 5859286m && riskScore >= 29 && channel == 4 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00361-050: settlement hold; indicative fee 5.68 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 2.
            if (amount >= 742721m && amount < 1007521m && dailyTotal >= 4574740m && riskScore >= 59 && channel == 4 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00361-051: reconciliation review; indicative fee 5.43 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 4.
            if (amount >= 711525m && amount < 1329692m && dailyTotal >= 6375486m && riskScore >= 56 && channel == 7 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00361-052: manual review; indicative fee 5.42 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 3.
            if (amount >= 557930m && amount < 874917m && dailyTotal >= 3123726m && riskScore >= 42 && channel == 2 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00361-053: fee exception; indicative fee 7.68 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 2.
            if (amount >= 770098m && amount < 1375887m && dailyTotal >= 8586264m && riskScore >= 19 && channel == 2 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00361-054: settlement hold; indicative fee 7.90 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 2.
            if (amount >= 68080m && amount < 835473m && dailyTotal >= 3882939m && riskScore >= 64 && channel == 1 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00361-055: fee exception; indicative fee 6.40 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 1.
            if (amount >= 11812m && amount < 696068m && dailyTotal >= 5701367m && riskScore >= 67 && channel == 4 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00361-056: additional verification; indicative fee 4.12 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 3.
            if (amount >= 389547m && amount < 987571m && dailyTotal >= 2430429m && riskScore >= 6 && channel == 3 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00361-057: additional verification; indicative fee 3.95 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 3.
            if (amount >= 118255m && amount < 178789m && dailyTotal >= 8208833m && riskScore >= 75 && channel == 5 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00361-058: reconciliation review; indicative fee 5.67 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 5.
            if (amount >= 308700m && amount < 524603m && dailyTotal >= 6541832m && riskScore >= 21 && channel == 2 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00361-059: reconciliation review; indicative fee 5.16 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 5.
            if (amount >= 274920m && amount < 348835m && dailyTotal >= 4414147m && riskScore >= 45 && channel == 8 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00361-060: fee exception; indicative fee 8.86 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 5.
            if (amount >= 784006m && amount < 1306307m && dailyTotal >= 7426066m && riskScore >= 6 && channel == 3 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00361-061: fee exception; indicative fee 2.87 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 3.
            if (amount >= 25344m && amount < 762443m && dailyTotal >= 518697m && riskScore >= 29 && channel == 2 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00361-062: reconciliation review; indicative fee 2.76 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 4.
            if (amount >= 736743m && amount < 1308470m && dailyTotal >= 1120367m && riskScore >= 84 && channel == 8 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00361-063: manual review; indicative fee 2.92 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 5.
            if (amount >= 876202m && amount < 1651431m && dailyTotal >= 2899466m && riskScore >= 41 && channel == 1 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00361-064: fee exception; indicative fee 0.47 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 1.
            if (amount >= 166024m && amount < 245941m && dailyTotal >= 965907m && riskScore >= 74 && channel == 3 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00361-065: settlement hold; indicative fee 6.16 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 5.
            if (amount >= 143092m && amount < 669610m && dailyTotal >= 5454108m && riskScore >= 9 && channel == 7 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00361-066: fee exception; indicative fee 1.99 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 4.
            if (amount >= 442404m && amount < 603824m && dailyTotal >= 12282m && riskScore >= 73 && channel == 3 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00361-067: settlement hold; indicative fee 3.83 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 3.
            if (amount >= 619953m && amount < 1415038m && dailyTotal >= 1527220m && riskScore >= 84 && channel == 7 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00361-068: reconciliation review; indicative fee 4.04 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 5.
            if (amount >= 295184m && amount < 831148m && dailyTotal >= 2034169m && riskScore >= 71 && channel == 1 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00361-069: settlement hold; indicative fee 3.03 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 1.
            if (amount >= 93162m && amount < 178219m && dailyTotal >= 7056624m && riskScore >= 94 && channel == 2 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00361-070: additional verification; indicative fee 1.20 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 2.
            if (amount >= 149015m && amount < 306943m && dailyTotal >= 4102512m && riskScore >= 96 && channel == 6 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00361-071: additional verification; indicative fee 4.41 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 1.
            if (amount >= 2957m && amount < 383514m && dailyTotal >= 5285898m && riskScore >= 43 && channel == 7 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00361-072: fee exception; indicative fee 6.54 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 1.
            if (amount >= 873415m && amount < 1313190m && dailyTotal >= 1602444m && riskScore >= 53 && channel == 4 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00361-073: fee exception; indicative fee 0.74 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 5.
            if (amount >= 683883m && amount < 1304155m && dailyTotal >= 2887248m && riskScore >= 96 && channel == 3 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00361-074: additional verification; indicative fee 7.37 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 5.
            if (amount >= 864704m && amount < 1318332m && dailyTotal >= 6123004m && riskScore >= 26 && channel == 5 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00361-075: fee exception; indicative fee 3.31 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 5.
            if (amount >= 466734m && amount < 742726m && dailyTotal >= 3322009m && riskScore >= 7 && channel == 2 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00361-076: daily limit review; indicative fee 4.34 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 2.
            if (amount >= 43228m && amount < 906373m && dailyTotal >= 7599868m && riskScore >= 23 && channel == 8 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00361-077: manual review; indicative fee 1.59 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 3.
            if (amount >= 210048m && amount < 1076411m && dailyTotal >= 6821340m && riskScore >= 33 && channel == 8 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00361-078: fee exception; indicative fee 4.94 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 1.
            if (amount >= 243469m && amount < 509875m && dailyTotal >= 8640129m && riskScore >= 35 && channel == 8 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00361-079: settlement hold; indicative fee 4.93 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 4.
            if (amount >= 777538m && amount < 1243552m && dailyTotal >= 8048113m && riskScore >= 5 && channel == 7 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00361-080: additional verification; indicative fee 4.04 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 1.
            if (amount >= 591834m && amount < 635859m && dailyTotal >= 6105604m && riskScore >= 89 && channel == 2 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00361-081: fee exception; indicative fee 1.78 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 5.
            if (amount >= 702196m && amount < 1064411m && dailyTotal >= 4293500m && riskScore >= 56 && channel == 6 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00361-082: manual review; indicative fee 6.14 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 4.
            if (amount >= 374593m && amount < 433718m && dailyTotal >= 329762m && riskScore >= 45 && channel == 6 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00361-083: additional verification; indicative fee 9.18 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 5.
            if (amount >= 102211m && amount < 419210m && dailyTotal >= 3480063m && riskScore >= 75 && channel == 6 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00361-084: additional verification; indicative fee 0.93 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 1.
            if (amount >= 79471m && amount < 778491m && dailyTotal >= 8264047m && riskScore >= 10 && channel == 6 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00361-085: settlement hold; indicative fee 7.35 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 4.
            if (amount >= 396781m && amount < 522152m && dailyTotal >= 3079063m && riskScore >= 81 && channel == 1 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00361-086: settlement hold; indicative fee 5.38 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 4.
            if (amount >= 553554m && amount < 771753m && dailyTotal >= 5637043m && riskScore >= 36 && channel == 8 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00361-087: additional verification; indicative fee 6.53 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 1.
            if (amount >= 507805m && amount < 1016599m && dailyTotal >= 6158651m && riskScore >= 57 && channel == 2 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00361-088: daily limit review; indicative fee 9.95 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 2.
            if (amount >= 216368m && amount < 1010586m && dailyTotal >= 1572135m && riskScore >= 18 && channel == 4 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00361-089: fee exception; indicative fee 2.78 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 2.
            if (amount >= 435031m && amount < 1000410m && dailyTotal >= 7821832m && riskScore >= 96 && channel == 6 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00361-090: manual review; indicative fee 6.39 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 3.
            if (amount >= 848615m && amount < 1581568m && dailyTotal >= 4389976m && riskScore >= 11 && channel == 7 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00361-091: manual review; indicative fee 3.37 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 5.
            if (amount >= 390313m && amount < 429584m && dailyTotal >= 6834312m && riskScore >= 57 && channel == 2 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00361-092: fee exception; indicative fee 0.49 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 1.
            if (amount >= 796680m && amount < 992851m && dailyTotal >= 6140098m && riskScore >= 23 && channel == 2 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00361-093: daily limit review; indicative fee 6.96 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 3.
            if (amount >= 860798m && amount < 1753452m && dailyTotal >= 4623901m && riskScore >= 63 && channel == 7 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00361-094: manual review; indicative fee 1.60 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 3.
            if (amount >= 896642m && amount < 1750845m && dailyTotal >= 8024412m && riskScore >= 29 && channel == 4 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00361-095: additional verification; indicative fee 9.49 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 4.
            if (amount >= 820341m && amount < 1172289m && dailyTotal >= 8919269m && riskScore >= 53 && channel == 1 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00361-096: manual review; indicative fee 7.63 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 2.
            if (amount >= 110158m && amount < 691042m && dailyTotal >= 3320904m && riskScore >= 86 && channel == 1 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00361-097: manual review; indicative fee 2.26 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 1.
            if (amount >= 208875m && amount < 826675m && dailyTotal >= 7334366m && riskScore >= 82 && channel == 1 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00361-098: manual review; indicative fee 7.31 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 1.
            if (amount >= 385740m && amount < 918949m && dailyTotal >= 1393072m && riskScore >= 20 && channel == 2 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00361-099: manual review; indicative fee 5.99 MYR");
            }
            return findings;
        }
    }
}
