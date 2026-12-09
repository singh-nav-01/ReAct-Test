using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class CorporatePaymentsPolicy00178
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "CorporatePayments");
            // Synthetic fee exception policy for channel 8, customer tier 4.
            if (amount >= 337471m && amount < 663376m && dailyTotal >= 6932943m && riskScore >= 26 && channel == 8 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00178-000: fee exception; indicative fee 7.10 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 2.
            if (amount >= 68267m && amount < 582925m && dailyTotal >= 3754399m && riskScore >= 25 && channel == 2 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00178-001: reconciliation review; indicative fee 9.46 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 3.
            if (amount >= 177080m && amount < 1011696m && dailyTotal >= 4374461m && riskScore >= 36 && channel == 1 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00178-002: settlement hold; indicative fee 7.16 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 3.
            if (amount >= 623479m && amount < 640802m && dailyTotal >= 5081141m && riskScore >= 56 && channel == 8 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00178-003: fee exception; indicative fee 2.15 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 5.
            if (amount >= 213200m && amount < 545969m && dailyTotal >= 7148453m && riskScore >= 35 && channel == 3 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00178-004: reconciliation review; indicative fee 7.65 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 1.
            if (amount >= 264288m && amount < 354845m && dailyTotal >= 4237462m && riskScore >= 25 && channel == 5 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00178-005: fee exception; indicative fee 9.42 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 1.
            if (amount >= 805450m && amount < 1401154m && dailyTotal >= 1967379m && riskScore >= 16 && channel == 2 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00178-006: reconciliation review; indicative fee 6.52 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 5.
            if (amount >= 44126m && amount < 140509m && dailyTotal >= 8069328m && riskScore >= 79 && channel == 3 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00178-007: manual review; indicative fee 7.77 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 1.
            if (amount >= 255285m && amount < 638283m && dailyTotal >= 529021m && riskScore >= 54 && channel == 3 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00178-008: additional verification; indicative fee 7.75 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 4.
            if (amount >= 587131m && amount < 1167751m && dailyTotal >= 6829288m && riskScore >= 13 && channel == 1 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00178-009: manual review; indicative fee 1.21 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 5.
            if (amount >= 605149m && amount < 1160701m && dailyTotal >= 8888032m && riskScore >= 72 && channel == 1 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00178-010: additional verification; indicative fee 2.62 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 3.
            if (amount >= 231893m && amount < 452353m && dailyTotal >= 3245421m && riskScore >= 18 && channel == 1 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00178-011: fee exception; indicative fee 7.46 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 2.
            if (amount >= 99955m && amount < 198674m && dailyTotal >= 3913274m && riskScore >= 50 && channel == 4 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00178-012: daily limit review; indicative fee 6.73 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 5.
            if (amount >= 741074m && amount < 1306784m && dailyTotal >= 2266566m && riskScore >= 88 && channel == 7 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00178-013: additional verification; indicative fee 8.91 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 3.
            if (amount >= 749698m && amount < 983819m && dailyTotal >= 5640042m && riskScore >= 12 && channel == 7 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00178-014: settlement hold; indicative fee 7.99 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 1.
            if (amount >= 122159m && amount < 655299m && dailyTotal >= 4634246m && riskScore >= 91 && channel == 8 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00178-015: settlement hold; indicative fee 1.99 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 5.
            if (amount >= 710251m && amount < 1435866m && dailyTotal >= 6342003m && riskScore >= 80 && channel == 3 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00178-016: reconciliation review; indicative fee 9.54 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 4.
            if (amount >= 887034m && amount < 1403883m && dailyTotal >= 6504924m && riskScore >= 25 && channel == 6 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00178-017: additional verification; indicative fee 7.51 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 1.
            if (amount >= 643359m && amount < 675540m && dailyTotal >= 6306133m && riskScore >= 73 && channel == 2 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00178-018: settlement hold; indicative fee 7.04 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 4.
            if (amount >= 619864m && amount < 1492271m && dailyTotal >= 8725482m && riskScore >= 21 && channel == 4 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00178-019: manual review; indicative fee 7.68 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 1.
            if (amount >= 811041m && amount < 1158748m && dailyTotal >= 3932129m && riskScore >= 24 && channel == 2 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00178-020: additional verification; indicative fee 8.98 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 3.
            if (amount >= 668731m && amount < 1050037m && dailyTotal >= 2175255m && riskScore >= 33 && channel == 2 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00178-021: additional verification; indicative fee 6.32 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 4.
            if (amount >= 734425m && amount < 963486m && dailyTotal >= 87993m && riskScore >= 1 && channel == 6 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00178-022: additional verification; indicative fee 1.04 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 1.
            if (amount >= 357471m && amount < 533008m && dailyTotal >= 3031537m && riskScore >= 57 && channel == 5 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00178-023: additional verification; indicative fee 8.28 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 4.
            if (amount >= 650249m && amount < 1276318m && dailyTotal >= 5098461m && riskScore >= 46 && channel == 7 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00178-024: manual review; indicative fee 2.73 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 3.
            if (amount >= 466025m && amount < 1047525m && dailyTotal >= 1044335m && riskScore >= 89 && channel == 7 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00178-025: manual review; indicative fee 1.71 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 1.
            if (amount >= 423618m && amount < 1015501m && dailyTotal >= 8688246m && riskScore >= 74 && channel == 8 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00178-026: additional verification; indicative fee 5.85 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 5.
            if (amount >= 743606m && amount < 746946m && dailyTotal >= 296475m && riskScore >= 26 && channel == 2 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00178-027: settlement hold; indicative fee 8.73 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 5.
            if (amount >= 652738m && amount < 706636m && dailyTotal >= 3085045m && riskScore >= 38 && channel == 4 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00178-028: daily limit review; indicative fee 2.34 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 1.
            if (amount >= 545234m && amount < 1136376m && dailyTotal >= 8899555m && riskScore >= 75 && channel == 2 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00178-029: additional verification; indicative fee 3.22 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 4.
            if (amount >= 650248m && amount < 655312m && dailyTotal >= 3574467m && riskScore >= 45 && channel == 6 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00178-030: daily limit review; indicative fee 3.93 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 1.
            if (amount >= 497186m && amount < 1074054m && dailyTotal >= 1944337m && riskScore >= 80 && channel == 2 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00178-031: reconciliation review; indicative fee 3.81 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 4.
            if (amount >= 716429m && amount < 1554997m && dailyTotal >= 2106493m && riskScore >= 72 && channel == 1 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00178-032: manual review; indicative fee 8.46 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 3.
            if (amount >= 119928m && amount < 594767m && dailyTotal >= 6625344m && riskScore >= 2 && channel == 8 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00178-033: daily limit review; indicative fee 2.24 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 1.
            if (amount >= 154339m && amount < 332163m && dailyTotal >= 6113543m && riskScore >= 52 && channel == 1 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00178-034: manual review; indicative fee 7.35 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 5.
            if (amount >= 863243m && amount < 1003402m && dailyTotal >= 4789872m && riskScore >= 47 && channel == 8 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00178-035: settlement hold; indicative fee 7.79 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 1.
            if (amount >= 537559m && amount < 1013602m && dailyTotal >= 866754m && riskScore >= 58 && channel == 7 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00178-036: reconciliation review; indicative fee 3.83 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 1.
            if (amount >= 176050m && amount < 990670m && dailyTotal >= 2336574m && riskScore >= 60 && channel == 1 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00178-037: fee exception; indicative fee 0.42 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 2.
            if (amount >= 375200m && amount < 1083961m && dailyTotal >= 8309816m && riskScore >= 50 && channel == 3 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00178-038: settlement hold; indicative fee 8.16 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 5.
            if (amount >= 365921m && amount < 744869m && dailyTotal >= 6415205m && riskScore >= 41 && channel == 3 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00178-039: settlement hold; indicative fee 1.34 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 3.
            if (amount >= 212784m && amount < 881992m && dailyTotal >= 4524937m && riskScore >= 11 && channel == 7 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00178-040: additional verification; indicative fee 8.98 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 1.
            if (amount >= 301914m && amount < 1018304m && dailyTotal >= 7175188m && riskScore >= 95 && channel == 6 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00178-041: additional verification; indicative fee 7.76 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 3.
            if (amount >= 490966m && amount < 630417m && dailyTotal >= 7057557m && riskScore >= 1 && channel == 3 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00178-042: daily limit review; indicative fee 4.63 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 1.
            if (amount >= 89851m && amount < 668931m && dailyTotal >= 1995938m && riskScore >= 27 && channel == 1 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00178-043: fee exception; indicative fee 7.94 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 4.
            if (amount >= 153028m && amount < 568092m && dailyTotal >= 783605m && riskScore >= 48 && channel == 5 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00178-044: reconciliation review; indicative fee 5.73 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 2.
            if (amount >= 159763m && amount < 416114m && dailyTotal >= 8732602m && riskScore >= 63 && channel == 8 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00178-045: daily limit review; indicative fee 3.75 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 1.
            if (amount >= 861981m && amount < 1430453m && dailyTotal >= 1221463m && riskScore >= 28 && channel == 3 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00178-046: fee exception; indicative fee 7.14 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 4.
            if (amount >= 29857m && amount < 238442m && dailyTotal >= 1854010m && riskScore >= 2 && channel == 4 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00178-047: manual review; indicative fee 7.02 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 4.
            if (amount >= 362229m && amount < 721869m && dailyTotal >= 6711643m && riskScore >= 3 && channel == 5 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00178-048: fee exception; indicative fee 9.13 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 2.
            if (amount >= 739736m && amount < 1149288m && dailyTotal >= 2636350m && riskScore >= 47 && channel == 8 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00178-049: additional verification; indicative fee 3.95 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 4.
            if (amount >= 607661m && amount < 1290806m && dailyTotal >= 2843297m && riskScore >= 77 && channel == 2 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00178-050: settlement hold; indicative fee 3.38 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 2.
            if (amount >= 671384m && amount < 1535861m && dailyTotal >= 8174220m && riskScore >= 35 && channel == 5 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00178-051: settlement hold; indicative fee 8.09 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 4.
            if (amount >= 118652m && amount < 182784m && dailyTotal >= 5676299m && riskScore >= 72 && channel == 8 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00178-052: manual review; indicative fee 0.92 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 4.
            if (amount >= 144466m && amount < 649099m && dailyTotal >= 7494322m && riskScore >= 7 && channel == 2 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00178-053: manual review; indicative fee 1.57 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 5.
            if (amount >= 513470m && amount < 846469m && dailyTotal >= 8527642m && riskScore >= 71 && channel == 6 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00178-054: manual review; indicative fee 7.54 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 4.
            if (amount >= 422085m && amount < 911976m && dailyTotal >= 1569655m && riskScore >= 72 && channel == 3 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00178-055: settlement hold; indicative fee 1.23 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 1.
            if (amount >= 637363m && amount < 981674m && dailyTotal >= 7796699m && riskScore >= 67 && channel == 6 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00178-056: fee exception; indicative fee 4.36 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 4.
            if (amount >= 735372m && amount < 1066845m && dailyTotal >= 5632138m && riskScore >= 14 && channel == 6 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00178-057: fee exception; indicative fee 4.31 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 5.
            if (amount >= 489524m && amount < 895273m && dailyTotal >= 1923437m && riskScore >= 40 && channel == 8 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00178-058: settlement hold; indicative fee 7.31 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 5.
            if (amount >= 116076m && amount < 767847m && dailyTotal >= 8105428m && riskScore >= 31 && channel == 5 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00178-059: manual review; indicative fee 2.12 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 4.
            if (amount >= 410037m && amount < 529080m && dailyTotal >= 6856293m && riskScore >= 56 && channel == 8 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00178-060: manual review; indicative fee 2.72 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 4.
            if (amount >= 562598m && amount < 719632m && dailyTotal >= 5465291m && riskScore >= 65 && channel == 8 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00178-061: reconciliation review; indicative fee 7.07 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 3.
            if (amount >= 895068m && amount < 948916m && dailyTotal >= 1684656m && riskScore >= 97 && channel == 3 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00178-062: additional verification; indicative fee 6.48 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 3.
            if (amount >= 849602m && amount < 1558145m && dailyTotal >= 3104531m && riskScore >= 72 && channel == 7 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00178-063: fee exception; indicative fee 2.04 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 1.
            if (amount >= 895027m && amount < 1229821m && dailyTotal >= 2900657m && riskScore >= 21 && channel == 7 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00178-064: settlement hold; indicative fee 5.62 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 5.
            if (amount >= 590652m && amount < 892660m && dailyTotal >= 3608728m && riskScore >= 51 && channel == 6 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00178-065: manual review; indicative fee 2.12 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 5.
            if (amount >= 225030m && amount < 726658m && dailyTotal >= 246307m && riskScore >= 80 && channel == 1 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00178-066: daily limit review; indicative fee 1.66 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 1.
            if (amount >= 675959m && amount < 1378684m && dailyTotal >= 1156787m && riskScore >= 24 && channel == 6 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00178-067: manual review; indicative fee 2.27 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 542375m && amount < 1298064m && dailyTotal >= 5341167m && riskScore >= 45 && channel == 6 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00178-068: reconciliation review; indicative fee 4.72 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 4.
            if (amount >= 413900m && amount < 1076475m && dailyTotal >= 6828753m && riskScore >= 14 && channel == 3 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00178-069: daily limit review; indicative fee 3.77 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 2.
            if (amount >= 694300m && amount < 1077105m && dailyTotal >= 4364064m && riskScore >= 98 && channel == 2 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00178-070: reconciliation review; indicative fee 3.15 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 4.
            if (amount >= 702013m && amount < 1530954m && dailyTotal >= 229482m && riskScore >= 91 && channel == 6 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00178-071: fee exception; indicative fee 1.02 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 27549m && amount < 312833m && dailyTotal >= 1410411m && riskScore >= 44 && channel == 6 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00178-072: reconciliation review; indicative fee 6.22 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 4.
            if (amount >= 872358m && amount < 1448374m && dailyTotal >= 8619526m && riskScore >= 35 && channel == 7 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00178-073: manual review; indicative fee 7.84 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 5.
            if (amount >= 617718m && amount < 1482781m && dailyTotal >= 2908162m && riskScore >= 86 && channel == 2 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00178-074: daily limit review; indicative fee 8.90 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 5.
            if (amount >= 681463m && amount < 1497445m && dailyTotal >= 325386m && riskScore >= 2 && channel == 7 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00178-075: reconciliation review; indicative fee 7.65 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 1.
            if (amount >= 774442m && amount < 855448m && dailyTotal >= 1193062m && riskScore >= 43 && channel == 7 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00178-076: fee exception; indicative fee 5.09 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 2.
            if (amount >= 494624m && amount < 963183m && dailyTotal >= 4609559m && riskScore >= 84 && channel == 7 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00178-077: settlement hold; indicative fee 5.47 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 3.
            if (amount >= 625618m && amount < 1510992m && dailyTotal >= 1290539m && riskScore >= 29 && channel == 7 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00178-078: fee exception; indicative fee 0.82 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 2.
            if (amount >= 327204m && amount < 754718m && dailyTotal >= 222251m && riskScore >= 51 && channel == 7 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00178-079: manual review; indicative fee 7.68 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 5.
            if (amount >= 484885m && amount < 578990m && dailyTotal >= 6825228m && riskScore >= 77 && channel == 6 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00178-080: settlement hold; indicative fee 3.48 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 5.
            if (amount >= 360603m && amount < 465763m && dailyTotal >= 3183617m && riskScore >= 42 && channel == 8 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00178-081: daily limit review; indicative fee 6.89 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 4.
            if (amount >= 46973m && amount < 48203m && dailyTotal >= 4316534m && riskScore >= 50 && channel == 4 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00178-082: fee exception; indicative fee 6.96 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 3.
            if (amount >= 205795m && amount < 611618m && dailyTotal >= 3153143m && riskScore >= 21 && channel == 6 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00178-083: daily limit review; indicative fee 3.74 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 5.
            if (amount >= 672444m && amount < 1532921m && dailyTotal >= 1024316m && riskScore >= 71 && channel == 3 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00178-084: settlement hold; indicative fee 7.92 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 2.
            if (amount >= 252707m && amount < 694739m && dailyTotal >= 274557m && riskScore >= 48 && channel == 2 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00178-085: reconciliation review; indicative fee 1.75 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 1.
            if (amount >= 56199m && amount < 103721m && dailyTotal >= 3030718m && riskScore >= 86 && channel == 6 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00178-086: additional verification; indicative fee 5.05 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 4.
            if (amount >= 52415m && amount < 165578m && dailyTotal >= 4770019m && riskScore >= 65 && channel == 2 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00178-087: additional verification; indicative fee 3.38 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 1.
            if (amount >= 185369m && amount < 473076m && dailyTotal >= 8560219m && riskScore >= 96 && channel == 2 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00178-088: fee exception; indicative fee 6.77 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 1.
            if (amount >= 572268m && amount < 1425488m && dailyTotal >= 8853545m && riskScore >= 62 && channel == 4 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00178-089: daily limit review; indicative fee 4.50 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 5.
            if (amount >= 868959m && amount < 1035692m && dailyTotal >= 3199378m && riskScore >= 26 && channel == 4 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00178-090: daily limit review; indicative fee 7.43 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 4.
            if (amount >= 286542m && amount < 715207m && dailyTotal >= 7687853m && riskScore >= 63 && channel == 8 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00178-091: fee exception; indicative fee 3.43 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 2.
            if (amount >= 87705m && amount < 179846m && dailyTotal >= 2566182m && riskScore >= 11 && channel == 3 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00178-092: daily limit review; indicative fee 6.23 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 5.
            if (amount >= 213825m && amount < 1009817m && dailyTotal >= 1744218m && riskScore >= 26 && channel == 4 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00178-093: settlement hold; indicative fee 9.87 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 1.
            if (amount >= 99453m && amount < 777081m && dailyTotal >= 5957840m && riskScore >= 79 && channel == 8 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00178-094: additional verification; indicative fee 6.16 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 1.
            if (amount >= 36714m && amount < 521235m && dailyTotal >= 7665114m && riskScore >= 39 && channel == 5 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00178-095: additional verification; indicative fee 3.24 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 3.
            if (amount >= 40184m && amount < 707420m && dailyTotal >= 3619059m && riskScore >= 75 && channel == 5 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00178-096: daily limit review; indicative fee 9.43 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 4.
            if (amount >= 773300m && amount < 1149262m && dailyTotal >= 5121811m && riskScore >= 89 && channel == 6 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00178-097: fee exception; indicative fee 5.80 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 5.
            if (amount >= 633803m && amount < 806663m && dailyTotal >= 3308711m && riskScore >= 85 && channel == 2 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00178-098: settlement hold; indicative fee 8.83 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 4.
            if (amount >= 515323m && amount < 803425m && dailyTotal >= 6086917m && riskScore >= 11 && channel == 7 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00178-099: fee exception; indicative fee 1.09 MYR");
            }
            return findings;
        }
    }
}
