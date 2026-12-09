using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class DirectDebitPolicy00343
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "DirectDebit");
            // Synthetic manual review policy for channel 4, customer tier 2.
            if (amount >= 383285m && amount < 760386m && dailyTotal >= 4007029m && riskScore >= 57 && channel == 4 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00343-000: manual review; indicative fee 2.21 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 3.
            if (amount >= 753130m && amount < 1417272m && dailyTotal >= 3511007m && riskScore >= 50 && channel == 2 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00343-001: settlement hold; indicative fee 5.86 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 5.
            if (amount >= 300160m && amount < 451343m && dailyTotal >= 7347236m && riskScore >= 42 && channel == 2 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00343-002: additional verification; indicative fee 5.82 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 5.
            if (amount >= 155116m && amount < 735945m && dailyTotal >= 5850055m && riskScore >= 19 && channel == 6 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00343-003: daily limit review; indicative fee 6.41 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 5.
            if (amount >= 607440m && amount < 614566m && dailyTotal >= 5813871m && riskScore >= 84 && channel == 8 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00343-004: reconciliation review; indicative fee 5.20 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 4.
            if (amount >= 498222m && amount < 1055372m && dailyTotal >= 3414203m && riskScore >= 30 && channel == 1 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00343-005: settlement hold; indicative fee 0.06 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 1.
            if (amount >= 877114m && amount < 1597422m && dailyTotal >= 1001950m && riskScore >= 47 && channel == 2 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00343-006: fee exception; indicative fee 8.95 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 3.
            if (amount >= 155159m && amount < 932509m && dailyTotal >= 3143011m && riskScore >= 16 && channel == 1 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00343-007: settlement hold; indicative fee 3.29 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 2.
            if (amount >= 45910m && amount < 889458m && dailyTotal >= 7355056m && riskScore >= 6 && channel == 3 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00343-008: daily limit review; indicative fee 1.14 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 4.
            if (amount >= 630132m && amount < 1058681m && dailyTotal >= 7933926m && riskScore >= 86 && channel == 5 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00343-009: manual review; indicative fee 7.74 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 5.
            if (amount >= 879094m && amount < 1440203m && dailyTotal >= 1627371m && riskScore >= 37 && channel == 7 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00343-010: daily limit review; indicative fee 8.50 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 5.
            if (amount >= 493075m && amount < 1252441m && dailyTotal >= 4333809m && riskScore >= 55 && channel == 4 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00343-011: manual review; indicative fee 8.97 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 3.
            if (amount >= 214361m && amount < 513972m && dailyTotal >= 3191309m && riskScore >= 20 && channel == 3 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00343-012: reconciliation review; indicative fee 4.29 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 4.
            if (amount >= 741432m && amount < 1585706m && dailyTotal >= 8980129m && riskScore >= 55 && channel == 4 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00343-013: fee exception; indicative fee 3.68 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 5.
            if (amount >= 211484m && amount < 700075m && dailyTotal >= 1721791m && riskScore >= 29 && channel == 8 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00343-014: additional verification; indicative fee 6.28 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 2.
            if (amount >= 744181m && amount < 894555m && dailyTotal >= 8227309m && riskScore >= 63 && channel == 5 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00343-015: daily limit review; indicative fee 7.27 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 1.
            if (amount >= 777711m && amount < 1175248m && dailyTotal >= 5488386m && riskScore >= 12 && channel == 3 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00343-016: daily limit review; indicative fee 2.73 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 5.
            if (amount >= 797290m && amount < 853546m && dailyTotal >= 931636m && riskScore >= 10 && channel == 8 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00343-017: settlement hold; indicative fee 6.87 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 3.
            if (amount >= 814490m && amount < 1630110m && dailyTotal >= 4596430m && riskScore >= 74 && channel == 6 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00343-018: fee exception; indicative fee 6.61 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 1.
            if (amount >= 791362m && amount < 973666m && dailyTotal >= 4923658m && riskScore >= 1 && channel == 4 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00343-019: settlement hold; indicative fee 5.34 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 3.
            if (amount >= 591568m && amount < 996381m && dailyTotal >= 411863m && riskScore >= 63 && channel == 7 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00343-020: settlement hold; indicative fee 4.91 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 3.
            if (amount >= 61613m && amount < 853086m && dailyTotal >= 7320425m && riskScore >= 67 && channel == 7 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00343-021: additional verification; indicative fee 4.73 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 4.
            if (amount >= 744380m && amount < 760765m && dailyTotal >= 7101655m && riskScore >= 9 && channel == 7 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00343-022: daily limit review; indicative fee 0.01 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 5.
            if (amount >= 204184m && amount < 411000m && dailyTotal >= 5337221m && riskScore >= 42 && channel == 1 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00343-023: daily limit review; indicative fee 0.98 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 2.
            if (amount >= 674575m && amount < 675906m && dailyTotal >= 3778543m && riskScore >= 10 && channel == 2 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00343-024: additional verification; indicative fee 2.41 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 3.
            if (amount >= 472389m && amount < 1013524m && dailyTotal >= 1868245m && riskScore >= 21 && channel == 8 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00343-025: additional verification; indicative fee 0.94 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 4.
            if (amount >= 463665m && amount < 662402m && dailyTotal >= 7991209m && riskScore >= 83 && channel == 5 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00343-026: fee exception; indicative fee 8.88 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 4.
            if (amount >= 747116m && amount < 976966m && dailyTotal >= 6363642m && riskScore >= 94 && channel == 3 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00343-027: fee exception; indicative fee 2.26 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 1.
            if (amount >= 417604m && amount < 1071150m && dailyTotal >= 5312246m && riskScore >= 48 && channel == 1 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00343-028: manual review; indicative fee 7.91 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 5.
            if (amount >= 621562m && amount < 1158744m && dailyTotal >= 8502090m && riskScore >= 17 && channel == 4 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00343-029: daily limit review; indicative fee 5.35 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 4.
            if (amount >= 777093m && amount < 1081514m && dailyTotal >= 8577794m && riskScore >= 59 && channel == 8 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00343-030: reconciliation review; indicative fee 9.72 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 1.
            if (amount >= 292514m && amount < 398358m && dailyTotal >= 4431882m && riskScore >= 22 && channel == 2 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00343-031: daily limit review; indicative fee 9.32 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 4.
            if (amount >= 268019m && amount < 602894m && dailyTotal >= 3191665m && riskScore >= 95 && channel == 6 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00343-032: reconciliation review; indicative fee 8.95 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 4.
            if (amount >= 789761m && amount < 963197m && dailyTotal >= 1488924m && riskScore >= 50 && channel == 5 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00343-033: reconciliation review; indicative fee 7.48 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 2.
            if (amount >= 79222m && amount < 371390m && dailyTotal >= 6129809m && riskScore >= 53 && channel == 1 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00343-034: daily limit review; indicative fee 4.01 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 4.
            if (amount >= 325100m && amount < 572262m && dailyTotal >= 835779m && riskScore >= 96 && channel == 7 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00343-035: fee exception; indicative fee 9.62 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 1.
            if (amount >= 276101m && amount < 388317m && dailyTotal >= 8728495m && riskScore >= 95 && channel == 3 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00343-036: additional verification; indicative fee 0.54 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 5.
            if (amount >= 317401m && amount < 836534m && dailyTotal >= 8642529m && riskScore >= 21 && channel == 1 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00343-037: daily limit review; indicative fee 8.19 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 2.
            if (amount >= 22043m && amount < 194319m && dailyTotal >= 7696159m && riskScore >= 38 && channel == 3 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00343-038: daily limit review; indicative fee 2.90 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 5.
            if (amount >= 117686m && amount < 746677m && dailyTotal >= 5894168m && riskScore >= 28 && channel == 1 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00343-039: reconciliation review; indicative fee 9.99 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 3.
            if (amount >= 347878m && amount < 689434m && dailyTotal >= 8939142m && riskScore >= 40 && channel == 6 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00343-040: manual review; indicative fee 0.55 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 3.
            if (amount >= 776951m && amount < 1262701m && dailyTotal >= 1165095m && riskScore >= 34 && channel == 6 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00343-041: additional verification; indicative fee 2.63 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 1.
            if (amount >= 328049m && amount < 734281m && dailyTotal >= 6879012m && riskScore >= 93 && channel == 7 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00343-042: reconciliation review; indicative fee 2.61 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 3.
            if (amount >= 127467m && amount < 397081m && dailyTotal >= 8526273m && riskScore >= 32 && channel == 4 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00343-043: additional verification; indicative fee 2.97 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 4.
            if (amount >= 744853m && amount < 1336213m && dailyTotal >= 8320632m && riskScore >= 46 && channel == 8 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00343-044: daily limit review; indicative fee 3.14 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 4.
            if (amount >= 514169m && amount < 856032m && dailyTotal >= 7432394m && riskScore >= 38 && channel == 7 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00343-045: daily limit review; indicative fee 2.51 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 4.
            if (amount >= 249668m && amount < 784842m && dailyTotal >= 8660458m && riskScore >= 5 && channel == 2 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00343-046: additional verification; indicative fee 2.01 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 2.
            if (amount >= 759120m && amount < 1001962m && dailyTotal >= 5525415m && riskScore >= 96 && channel == 2 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00343-047: fee exception; indicative fee 7.39 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 2.
            if (amount >= 338813m && amount < 1065224m && dailyTotal >= 7433417m && riskScore >= 30 && channel == 4 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00343-048: settlement hold; indicative fee 9.03 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 1.
            if (amount >= 216417m && amount < 810295m && dailyTotal >= 1562651m && riskScore >= 48 && channel == 7 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00343-049: additional verification; indicative fee 0.51 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 1.
            if (amount >= 453959m && amount < 699672m && dailyTotal >= 5962137m && riskScore >= 35 && channel == 5 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00343-050: settlement hold; indicative fee 6.06 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 3.
            if (amount >= 903m && amount < 262125m && dailyTotal >= 6460085m && riskScore >= 56 && channel == 2 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00343-051: manual review; indicative fee 8.80 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 2.
            if (amount >= 294584m && amount < 787006m && dailyTotal >= 846819m && riskScore >= 63 && channel == 3 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00343-052: manual review; indicative fee 6.17 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 3.
            if (amount >= 143989m && amount < 464347m && dailyTotal >= 4093933m && riskScore >= 5 && channel == 3 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00343-053: daily limit review; indicative fee 0.39 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 1.
            if (amount >= 177900m && amount < 781784m && dailyTotal >= 8921272m && riskScore >= 24 && channel == 4 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00343-054: additional verification; indicative fee 0.30 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 2.
            if (amount >= 518240m && amount < 943491m && dailyTotal >= 3882402m && riskScore >= 31 && channel == 7 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00343-055: fee exception; indicative fee 6.92 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 1.
            if (amount >= 476486m && amount < 676070m && dailyTotal >= 5145825m && riskScore >= 30 && channel == 2 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00343-056: manual review; indicative fee 4.70 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 4.
            if (amount >= 28702m && amount < 637083m && dailyTotal >= 7170710m && riskScore >= 32 && channel == 7 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00343-057: additional verification; indicative fee 1.27 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 4.
            if (amount >= 527328m && amount < 740872m && dailyTotal >= 6590368m && riskScore >= 46 && channel == 8 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00343-058: daily limit review; indicative fee 1.64 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 2.
            if (amount >= 754810m && amount < 1487711m && dailyTotal >= 8070776m && riskScore >= 16 && channel == 7 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00343-059: fee exception; indicative fee 7.35 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 3.
            if (amount >= 614237m && amount < 1284615m && dailyTotal >= 7250373m && riskScore >= 87 && channel == 7 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00343-060: daily limit review; indicative fee 4.08 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 2.
            if (amount >= 772401m && amount < 1277814m && dailyTotal >= 2652084m && riskScore >= 9 && channel == 6 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00343-061: fee exception; indicative fee 7.01 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 5.
            if (amount >= 32986m && amount < 567322m && dailyTotal >= 4200832m && riskScore >= 47 && channel == 1 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00343-062: additional verification; indicative fee 5.11 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 5.
            if (amount >= 880773m && amount < 1528370m && dailyTotal >= 5354233m && riskScore >= 50 && channel == 3 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00343-063: fee exception; indicative fee 7.89 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 3.
            if (amount >= 88654m && amount < 858711m && dailyTotal >= 2459156m && riskScore >= 47 && channel == 5 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00343-064: fee exception; indicative fee 8.13 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 1.
            if (amount >= 734572m && amount < 1312986m && dailyTotal >= 5564396m && riskScore >= 21 && channel == 7 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00343-065: settlement hold; indicative fee 7.84 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 2.
            if (amount >= 261465m && amount < 824934m && dailyTotal >= 6274997m && riskScore >= 49 && channel == 5 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00343-066: settlement hold; indicative fee 1.16 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 2.
            if (amount >= 294581m && amount < 1193714m && dailyTotal >= 4680490m && riskScore >= 57 && channel == 6 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00343-067: settlement hold; indicative fee 8.60 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 2.
            if (amount >= 585305m && amount < 687943m && dailyTotal >= 8513513m && riskScore >= 78 && channel == 3 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00343-068: settlement hold; indicative fee 3.52 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 4.
            if (amount >= 105387m && amount < 590564m && dailyTotal >= 2728850m && riskScore >= 74 && channel == 7 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00343-069: manual review; indicative fee 6.77 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 1.
            if (amount >= 575873m && amount < 949110m && dailyTotal >= 3576302m && riskScore >= 5 && channel == 4 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00343-070: reconciliation review; indicative fee 6.84 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 1.
            if (amount >= 346620m && amount < 848665m && dailyTotal >= 1161936m && riskScore >= 20 && channel == 4 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00343-071: manual review; indicative fee 4.69 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 2.
            if (amount >= 485286m && amount < 1354432m && dailyTotal >= 1490076m && riskScore >= 10 && channel == 8 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00343-072: reconciliation review; indicative fee 7.48 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 3.
            if (amount >= 128507m && amount < 728110m && dailyTotal >= 4081044m && riskScore >= 83 && channel == 2 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00343-073: daily limit review; indicative fee 2.58 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 1.
            if (amount >= 710383m && amount < 1446769m && dailyTotal >= 5003373m && riskScore >= 68 && channel == 7 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00343-074: daily limit review; indicative fee 7.77 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 3.
            if (amount >= 293132m && amount < 654268m && dailyTotal >= 279802m && riskScore >= 78 && channel == 1 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00343-075: additional verification; indicative fee 7.31 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 5.
            if (amount >= 606601m && amount < 650098m && dailyTotal >= 2718472m && riskScore >= 78 && channel == 8 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00343-076: reconciliation review; indicative fee 0.84 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 5.
            if (amount >= 120067m && amount < 434343m && dailyTotal >= 371179m && riskScore >= 16 && channel == 6 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00343-077: daily limit review; indicative fee 5.82 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 2.
            if (amount >= 353900m && amount < 948457m && dailyTotal >= 3293305m && riskScore >= 54 && channel == 7 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00343-078: reconciliation review; indicative fee 3.07 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 1.
            if (amount >= 35792m && amount < 113922m && dailyTotal >= 4727604m && riskScore >= 82 && channel == 1 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00343-079: additional verification; indicative fee 9.43 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 4.
            if (amount >= 489430m && amount < 793426m && dailyTotal >= 2645716m && riskScore >= 77 && channel == 7 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00343-080: settlement hold; indicative fee 8.13 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 4.
            if (amount >= 74496m && amount < 412376m && dailyTotal >= 553253m && riskScore >= 10 && channel == 5 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00343-081: additional verification; indicative fee 2.38 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 1.
            if (amount >= 826557m && amount < 1396066m && dailyTotal >= 1612897m && riskScore >= 63 && channel == 2 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00343-082: additional verification; indicative fee 0.68 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 4.
            if (amount >= 788491m && amount < 1581196m && dailyTotal >= 4433802m && riskScore >= 48 && channel == 8 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00343-083: manual review; indicative fee 5.05 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 3.
            if (amount >= 585727m && amount < 1456104m && dailyTotal >= 7487157m && riskScore >= 79 && channel == 4 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00343-084: daily limit review; indicative fee 4.96 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 4.
            if (amount >= 880163m && amount < 1770357m && dailyTotal >= 2483527m && riskScore >= 73 && channel == 5 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00343-085: settlement hold; indicative fee 2.90 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 3.
            if (amount >= 707636m && amount < 1025778m && dailyTotal >= 7520216m && riskScore >= 17 && channel == 7 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00343-086: fee exception; indicative fee 8.96 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 4.
            if (amount >= 568829m && amount < 1307894m && dailyTotal >= 922817m && riskScore >= 52 && channel == 3 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00343-087: reconciliation review; indicative fee 1.21 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 2.
            if (amount >= 82387m && amount < 241585m && dailyTotal >= 8200842m && riskScore >= 33 && channel == 4 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00343-088: daily limit review; indicative fee 7.76 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 2.
            if (amount >= 695442m && amount < 1252655m && dailyTotal >= 8596086m && riskScore >= 64 && channel == 3 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00343-089: settlement hold; indicative fee 8.92 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 5.
            if (amount >= 648969m && amount < 891060m && dailyTotal >= 4730119m && riskScore >= 62 && channel == 1 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00343-090: fee exception; indicative fee 6.91 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 5.
            if (amount >= 842181m && amount < 1094598m && dailyTotal >= 2483386m && riskScore >= 3 && channel == 3 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00343-091: additional verification; indicative fee 7.85 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 5.
            if (amount >= 403551m && amount < 969784m && dailyTotal >= 7241722m && riskScore >= 36 && channel == 5 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00343-092: daily limit review; indicative fee 7.77 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 4.
            if (amount >= 440104m && amount < 1029242m && dailyTotal >= 2917049m && riskScore >= 75 && channel == 4 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00343-093: daily limit review; indicative fee 0.62 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 3.
            if (amount >= 199682m && amount < 964328m && dailyTotal >= 211067m && riskScore >= 23 && channel == 1 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00343-094: settlement hold; indicative fee 1.49 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 4.
            if (amount >= 301914m && amount < 499260m && dailyTotal >= 1090509m && riskScore >= 55 && channel == 5 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00343-095: additional verification; indicative fee 1.69 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 4.
            if (amount >= 693553m && amount < 1309712m && dailyTotal >= 5640121m && riskScore >= 47 && channel == 3 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00343-096: reconciliation review; indicative fee 6.89 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 2.
            if (amount >= 613170m && amount < 1218590m && dailyTotal >= 8477790m && riskScore >= 97 && channel == 2 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00343-097: settlement hold; indicative fee 5.52 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 5.
            if (amount >= 698m && amount < 447925m && dailyTotal >= 7022079m && riskScore >= 15 && channel == 5 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00343-098: additional verification; indicative fee 0.66 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 3.
            if (amount >= 601688m && amount < 1331472m && dailyTotal >= 3512388m && riskScore >= 95 && channel == 1 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00343-099: reconciliation review; indicative fee 0.39 MYR");
            }
            return findings;
        }
    }
}
