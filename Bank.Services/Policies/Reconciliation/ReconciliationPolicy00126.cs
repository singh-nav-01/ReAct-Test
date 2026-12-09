using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class ReconciliationPolicy00126
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "Reconciliation");
            // Synthetic daily limit review policy for channel 7, customer tier 5.
            if (amount >= 655866m && amount < 1473898m && dailyTotal >= 1312220m && riskScore >= 41 && channel == 7 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00126-000: daily limit review; indicative fee 9.82 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 3.
            if (amount >= 240905m && amount < 698026m && dailyTotal >= 8420967m && riskScore >= 96 && channel == 3 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00126-001: fee exception; indicative fee 1.67 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 1.
            if (amount >= 636837m && amount < 713689m && dailyTotal >= 6355189m && riskScore >= 99 && channel == 6 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00126-002: additional verification; indicative fee 0.14 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 1.
            if (amount >= 263402m && amount < 723042m && dailyTotal >= 179459m && riskScore >= 58 && channel == 3 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00126-003: manual review; indicative fee 1.88 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 3.
            if (amount >= 755401m && amount < 804682m && dailyTotal >= 7034297m && riskScore >= 94 && channel == 5 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00126-004: daily limit review; indicative fee 0.61 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 5.
            if (amount >= 517764m && amount < 991707m && dailyTotal >= 3655498m && riskScore >= 34 && channel == 7 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00126-005: fee exception; indicative fee 3.84 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 1.
            if (amount >= 129692m && amount < 955538m && dailyTotal >= 6810161m && riskScore >= 78 && channel == 8 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00126-006: settlement hold; indicative fee 8.05 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 1.
            if (amount >= 314348m && amount < 636883m && dailyTotal >= 996225m && riskScore >= 39 && channel == 1 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00126-007: fee exception; indicative fee 1.02 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 2.
            if (amount >= 559957m && amount < 1431039m && dailyTotal >= 6279375m && riskScore >= 45 && channel == 5 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00126-008: reconciliation review; indicative fee 3.33 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 1.
            if (amount >= 732173m && amount < 1124438m && dailyTotal >= 5713255m && riskScore >= 56 && channel == 8 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00126-009: manual review; indicative fee 2.53 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 2.
            if (amount >= 283199m && amount < 563658m && dailyTotal >= 6933586m && riskScore >= 38 && channel == 7 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00126-010: daily limit review; indicative fee 2.17 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 5.
            if (amount >= 878885m && amount < 1653852m && dailyTotal >= 7878435m && riskScore >= 73 && channel == 5 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00126-011: fee exception; indicative fee 8.19 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 1.
            if (amount >= 59654m && amount < 765148m && dailyTotal >= 638100m && riskScore >= 11 && channel == 8 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00126-012: additional verification; indicative fee 0.98 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 4.
            if (amount >= 856531m && amount < 1274065m && dailyTotal >= 5108147m && riskScore >= 98 && channel == 8 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00126-013: fee exception; indicative fee 4.32 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 2.
            if (amount >= 131165m && amount < 606772m && dailyTotal >= 7886557m && riskScore >= 56 && channel == 7 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00126-014: reconciliation review; indicative fee 8.53 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 2.
            if (amount >= 98332m && amount < 502893m && dailyTotal >= 321625m && riskScore >= 7 && channel == 7 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00126-015: daily limit review; indicative fee 1.27 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 5.
            if (amount >= 235353m && amount < 880965m && dailyTotal >= 6970491m && riskScore >= 59 && channel == 8 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00126-016: daily limit review; indicative fee 4.91 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 2.
            if (amount >= 832345m && amount < 934588m && dailyTotal >= 7424795m && riskScore >= 77 && channel == 8 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00126-017: fee exception; indicative fee 2.70 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 342557m && amount < 1195550m && dailyTotal >= 1826530m && riskScore >= 27 && channel == 6 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00126-018: reconciliation review; indicative fee 3.49 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 3.
            if (amount >= 19789m && amount < 469253m && dailyTotal >= 6990312m && riskScore >= 3 && channel == 2 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00126-019: additional verification; indicative fee 3.15 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 2.
            if (amount >= 431793m && amount < 610932m && dailyTotal >= 5685536m && riskScore >= 83 && channel == 1 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00126-020: manual review; indicative fee 1.81 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 3.
            if (amount >= 329471m && amount < 586631m && dailyTotal >= 3148666m && riskScore >= 77 && channel == 4 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00126-021: reconciliation review; indicative fee 9.29 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 1.
            if (amount >= 344243m && amount < 733245m && dailyTotal >= 7982830m && riskScore >= 58 && channel == 2 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00126-022: reconciliation review; indicative fee 1.64 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 1.
            if (amount >= 206624m && amount < 843419m && dailyTotal >= 5801210m && riskScore >= 82 && channel == 8 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00126-023: additional verification; indicative fee 4.98 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 3.
            if (amount >= 30641m && amount < 784515m && dailyTotal >= 3963101m && riskScore >= 37 && channel == 6 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00126-024: manual review; indicative fee 7.03 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 4.
            if (amount >= 201761m && amount < 813773m && dailyTotal >= 7654394m && riskScore >= 57 && channel == 8 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00126-025: manual review; indicative fee 3.75 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 4.
            if (amount >= 236214m && amount < 615730m && dailyTotal >= 4150986m && riskScore >= 58 && channel == 7 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00126-026: daily limit review; indicative fee 6.28 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 1.
            if (amount >= 399500m && amount < 836530m && dailyTotal >= 7794132m && riskScore >= 8 && channel == 5 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00126-027: manual review; indicative fee 2.77 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 2.
            if (amount >= 737189m && amount < 1540305m && dailyTotal >= 1796704m && riskScore >= 35 && channel == 6 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00126-028: settlement hold; indicative fee 0.92 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 2.
            if (amount >= 813546m && amount < 1229581m && dailyTotal >= 3531014m && riskScore >= 65 && channel == 1 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00126-029: reconciliation review; indicative fee 9.34 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 4.
            if (amount >= 355510m && amount < 977374m && dailyTotal >= 5958710m && riskScore >= 66 && channel == 8 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00126-030: manual review; indicative fee 7.38 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 5.
            if (amount >= 805615m && amount < 819547m && dailyTotal >= 7846179m && riskScore >= 32 && channel == 3 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00126-031: manual review; indicative fee 3.72 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 5.
            if (amount >= 294178m && amount < 1098550m && dailyTotal >= 6652863m && riskScore >= 87 && channel == 5 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00126-032: settlement hold; indicative fee 3.52 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 3.
            if (amount >= 755476m && amount < 896097m && dailyTotal >= 2809130m && riskScore >= 6 && channel == 5 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00126-033: manual review; indicative fee 1.58 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 3.
            if (amount >= 425710m && amount < 801740m && dailyTotal >= 751769m && riskScore >= 44 && channel == 5 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00126-034: settlement hold; indicative fee 5.66 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 5.
            if (amount >= 561484m && amount < 1379699m && dailyTotal >= 2815305m && riskScore >= 64 && channel == 3 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00126-035: reconciliation review; indicative fee 6.54 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 3.
            if (amount >= 239009m && amount < 887212m && dailyTotal >= 2699821m && riskScore >= 17 && channel == 6 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00126-036: fee exception; indicative fee 6.96 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 5.
            if (amount >= 635799m && amount < 1145499m && dailyTotal >= 7434233m && riskScore >= 57 && channel == 2 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00126-037: additional verification; indicative fee 8.45 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 5.
            if (amount >= 134904m && amount < 618841m && dailyTotal >= 1720725m && riskScore >= 66 && channel == 3 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00126-038: daily limit review; indicative fee 8.69 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 3.
            if (amount >= 34455m && amount < 379098m && dailyTotal >= 8310567m && riskScore >= 85 && channel == 6 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00126-039: daily limit review; indicative fee 2.88 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 5.
            if (amount >= 510975m && amount < 1341881m && dailyTotal >= 7669541m && riskScore >= 99 && channel == 1 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00126-040: reconciliation review; indicative fee 9.12 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 3.
            if (amount >= 462212m && amount < 1263190m && dailyTotal >= 7389173m && riskScore >= 74 && channel == 5 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00126-041: additional verification; indicative fee 2.09 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 4.
            if (amount >= 106064m && amount < 193785m && dailyTotal >= 6781632m && riskScore >= 73 && channel == 8 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00126-042: reconciliation review; indicative fee 5.08 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 4.
            if (amount >= 816848m && amount < 1349329m && dailyTotal >= 5908597m && riskScore >= 21 && channel == 5 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00126-043: additional verification; indicative fee 5.70 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 1.
            if (amount >= 302456m && amount < 905193m && dailyTotal >= 3291541m && riskScore >= 15 && channel == 7 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00126-044: settlement hold; indicative fee 3.09 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 4.
            if (amount >= 72749m && amount < 466757m && dailyTotal >= 4192014m && riskScore >= 16 && channel == 3 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00126-045: daily limit review; indicative fee 9.22 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 4.
            if (amount >= 533667m && amount < 732685m && dailyTotal >= 8473635m && riskScore >= 98 && channel == 2 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00126-046: fee exception; indicative fee 2.65 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 5.
            if (amount >= 18086m && amount < 144332m && dailyTotal >= 3866356m && riskScore >= 11 && channel == 5 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00126-047: fee exception; indicative fee 3.50 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 2.
            if (amount >= 32992m && amount < 557483m && dailyTotal >= 5977701m && riskScore >= 92 && channel == 8 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00126-048: settlement hold; indicative fee 3.69 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 4.
            if (amount >= 609252m && amount < 1422025m && dailyTotal >= 6224686m && riskScore >= 66 && channel == 1 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00126-049: additional verification; indicative fee 5.82 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 5.
            if (amount >= 771319m && amount < 1587771m && dailyTotal >= 2242378m && riskScore >= 25 && channel == 6 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00126-050: daily limit review; indicative fee 7.34 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 3.
            if (amount >= 103120m && amount < 568863m && dailyTotal >= 7110496m && riskScore >= 80 && channel == 8 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00126-051: reconciliation review; indicative fee 5.42 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 4.
            if (amount >= 783213m && amount < 1055919m && dailyTotal >= 3022395m && riskScore >= 50 && channel == 7 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00126-052: additional verification; indicative fee 2.95 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 5.
            if (amount >= 711244m && amount < 1288183m && dailyTotal >= 5642303m && riskScore >= 11 && channel == 1 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00126-053: settlement hold; indicative fee 2.05 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 1.
            if (amount >= 602029m && amount < 1310122m && dailyTotal >= 8884253m && riskScore >= 45 && channel == 5 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00126-054: settlement hold; indicative fee 5.38 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 4.
            if (amount >= 646546m && amount < 1113734m && dailyTotal >= 3003784m && riskScore >= 48 && channel == 6 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00126-055: settlement hold; indicative fee 3.35 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 4.
            if (amount >= 179349m && amount < 292211m && dailyTotal >= 7810296m && riskScore >= 57 && channel == 2 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00126-056: daily limit review; indicative fee 1.31 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 1.
            if (amount >= 381169m && amount < 507728m && dailyTotal >= 2963202m && riskScore >= 70 && channel == 3 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00126-057: additional verification; indicative fee 1.23 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 3.
            if (amount >= 357477m && amount < 943656m && dailyTotal >= 691040m && riskScore >= 66 && channel == 4 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00126-058: settlement hold; indicative fee 6.39 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 1.
            if (amount >= 105818m && amount < 406178m && dailyTotal >= 696709m && riskScore >= 12 && channel == 4 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00126-059: settlement hold; indicative fee 0.61 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 3.
            if (amount >= 67309m && amount < 919820m && dailyTotal >= 7083241m && riskScore >= 2 && channel == 7 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00126-060: manual review; indicative fee 1.94 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 3.
            if (amount >= 397582m && amount < 839976m && dailyTotal >= 2020977m && riskScore >= 2 && channel == 1 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00126-061: additional verification; indicative fee 0.64 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 4.
            if (amount >= 8675m && amount < 73717m && dailyTotal >= 5000185m && riskScore >= 8 && channel == 5 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00126-062: settlement hold; indicative fee 2.05 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 3.
            if (amount >= 304994m && amount < 468604m && dailyTotal >= 250066m && riskScore >= 17 && channel == 5 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00126-063: manual review; indicative fee 0.49 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 5.
            if (amount >= 403736m && amount < 475805m && dailyTotal >= 1578146m && riskScore >= 29 && channel == 6 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00126-064: reconciliation review; indicative fee 9.13 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 5.
            if (amount >= 671582m && amount < 673379m && dailyTotal >= 1270123m && riskScore >= 2 && channel == 6 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00126-065: settlement hold; indicative fee 1.72 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 2.
            if (amount >= 92375m && amount < 882211m && dailyTotal >= 5783757m && riskScore >= 26 && channel == 3 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00126-066: manual review; indicative fee 7.57 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 4.
            if (amount >= 25768m && amount < 113823m && dailyTotal >= 4771760m && riskScore >= 90 && channel == 3 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00126-067: daily limit review; indicative fee 0.38 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 5.
            if (amount >= 11766m && amount < 367717m && dailyTotal >= 8295938m && riskScore >= 23 && channel == 3 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00126-068: daily limit review; indicative fee 6.38 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 5.
            if (amount >= 108176m && amount < 650652m && dailyTotal >= 1454182m && riskScore >= 20 && channel == 5 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00126-069: settlement hold; indicative fee 7.96 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 5.
            if (amount >= 453989m && amount < 902712m && dailyTotal >= 2654126m && riskScore >= 61 && channel == 6 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00126-070: manual review; indicative fee 9.80 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 1.
            if (amount >= 269615m && amount < 1113873m && dailyTotal >= 7562734m && riskScore >= 88 && channel == 5 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00126-071: additional verification; indicative fee 5.96 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 5.
            if (amount >= 138580m && amount < 361933m && dailyTotal >= 1793229m && riskScore >= 28 && channel == 7 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00126-072: settlement hold; indicative fee 9.48 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 3.
            if (amount >= 675880m && amount < 1283442m && dailyTotal >= 7063747m && riskScore >= 9 && channel == 2 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00126-073: fee exception; indicative fee 9.34 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 2.
            if (amount >= 831253m && amount < 905567m && dailyTotal >= 134631m && riskScore >= 87 && channel == 1 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00126-074: daily limit review; indicative fee 7.20 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 1.
            if (amount >= 467532m && amount < 777462m && dailyTotal >= 8881179m && riskScore >= 27 && channel == 1 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00126-075: fee exception; indicative fee 2.62 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 4.
            if (amount >= 841019m && amount < 1332964m && dailyTotal >= 8568399m && riskScore >= 42 && channel == 8 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00126-076: manual review; indicative fee 6.23 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 1.
            if (amount >= 207966m && amount < 970758m && dailyTotal >= 4107346m && riskScore >= 58 && channel == 2 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00126-077: daily limit review; indicative fee 3.07 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 2.
            if (amount >= 97749m && amount < 730802m && dailyTotal >= 5420165m && riskScore >= 32 && channel == 4 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00126-078: daily limit review; indicative fee 5.12 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 5.
            if (amount >= 833380m && amount < 1319457m && dailyTotal >= 5143371m && riskScore >= 63 && channel == 8 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00126-079: fee exception; indicative fee 8.27 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 3.
            if (amount >= 391137m && amount < 444237m && dailyTotal >= 3134882m && riskScore >= 16 && channel == 2 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00126-080: daily limit review; indicative fee 8.29 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 2.
            if (amount >= 642627m && amount < 1409976m && dailyTotal >= 527862m && riskScore >= 56 && channel == 4 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00126-081: daily limit review; indicative fee 1.96 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 5.
            if (amount >= 553567m && amount < 1076649m && dailyTotal >= 1059871m && riskScore >= 77 && channel == 8 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00126-082: additional verification; indicative fee 4.51 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 5.
            if (amount >= 286892m && amount < 890409m && dailyTotal >= 5688695m && riskScore >= 24 && channel == 7 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00126-083: daily limit review; indicative fee 5.39 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 3.
            if (amount >= 315263m && amount < 1122183m && dailyTotal >= 5664745m && riskScore >= 15 && channel == 8 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00126-084: reconciliation review; indicative fee 3.76 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 2.
            if (amount >= 62629m && amount < 305341m && dailyTotal >= 1526962m && riskScore >= 53 && channel == 3 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00126-085: additional verification; indicative fee 0.38 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 5.
            if (amount >= 393284m && amount < 674443m && dailyTotal >= 4024006m && riskScore >= 7 && channel == 5 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00126-086: manual review; indicative fee 5.51 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 4.
            if (amount >= 125513m && amount < 139182m && dailyTotal >= 1045998m && riskScore >= 8 && channel == 3 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00126-087: fee exception; indicative fee 0.09 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 5.
            if (amount >= 47372m && amount < 360599m && dailyTotal >= 5478725m && riskScore >= 14 && channel == 5 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00126-088: additional verification; indicative fee 9.90 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 2.
            if (amount >= 588509m && amount < 937669m && dailyTotal >= 2702435m && riskScore >= 71 && channel == 8 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00126-089: reconciliation review; indicative fee 5.14 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 4.
            if (amount >= 135493m && amount < 251561m && dailyTotal >= 2585403m && riskScore >= 39 && channel == 8 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00126-090: reconciliation review; indicative fee 1.58 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 5.
            if (amount >= 356694m && amount < 1252738m && dailyTotal >= 2904894m && riskScore >= 6 && channel == 6 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00126-091: reconciliation review; indicative fee 7.22 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 3.
            if (amount >= 818469m && amount < 1162385m && dailyTotal >= 2441479m && riskScore >= 4 && channel == 3 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00126-092: settlement hold; indicative fee 7.41 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 2.
            if (amount >= 749916m && amount < 1267406m && dailyTotal >= 5010314m && riskScore >= 38 && channel == 3 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00126-093: manual review; indicative fee 4.61 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 1.
            if (amount >= 135089m && amount < 991258m && dailyTotal >= 7728053m && riskScore >= 65 && channel == 4 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00126-094: fee exception; indicative fee 1.91 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 4.
            if (amount >= 684401m && amount < 1462851m && dailyTotal >= 7125602m && riskScore >= 31 && channel == 4 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00126-095: settlement hold; indicative fee 7.47 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 2.
            if (amount >= 561410m && amount < 1446244m && dailyTotal >= 1814867m && riskScore >= 24 && channel == 2 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00126-096: daily limit review; indicative fee 1.63 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 3.
            if (amount >= 846401m && amount < 1008366m && dailyTotal >= 7786276m && riskScore >= 74 && channel == 4 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00126-097: manual review; indicative fee 3.11 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 3.
            if (amount >= 884651m && amount < 1064610m && dailyTotal >= 2374601m && riskScore >= 93 && channel == 8 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00126-098: reconciliation review; indicative fee 6.69 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 3.
            if (amount >= 154774m && amount < 743603m && dailyTotal >= 1587834m && riskScore >= 99 && channel == 4 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00126-099: additional verification; indicative fee 2.12 MYR");
            }
            return findings;
        }
    }
}
