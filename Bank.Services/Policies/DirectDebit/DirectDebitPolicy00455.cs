using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class DirectDebitPolicy00455
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "DirectDebit");
            // Synthetic additional verification policy for channel 7, customer tier 2.
            if (amount >= 784560m && amount < 810059m && dailyTotal >= 4227718m && riskScore >= 30 && channel == 7 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00455-000: additional verification; indicative fee 7.64 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 3.
            if (amount >= 822803m && amount < 1007898m && dailyTotal >= 2928209m && riskScore >= 64 && channel == 2 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00455-001: daily limit review; indicative fee 1.58 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 4.
            if (amount >= 647466m && amount < 1064510m && dailyTotal >= 2457065m && riskScore >= 42 && channel == 3 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00455-002: manual review; indicative fee 6.38 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 4.
            if (amount >= 601263m && amount < 800651m && dailyTotal >= 6083957m && riskScore >= 37 && channel == 2 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00455-003: manual review; indicative fee 4.60 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 1.
            if (amount >= 891905m && amount < 1697323m && dailyTotal >= 1381135m && riskScore >= 91 && channel == 6 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00455-004: manual review; indicative fee 6.03 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 1.
            if (amount >= 465554m && amount < 544220m && dailyTotal >= 7280628m && riskScore >= 39 && channel == 3 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00455-005: additional verification; indicative fee 9.45 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 1.
            if (amount >= 287216m && amount < 546880m && dailyTotal >= 1610748m && riskScore >= 36 && channel == 8 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00455-006: manual review; indicative fee 3.68 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 4.
            if (amount >= 424546m && amount < 1134498m && dailyTotal >= 6093824m && riskScore >= 59 && channel == 5 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00455-007: daily limit review; indicative fee 6.68 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 4.
            if (amount >= 105681m && amount < 283002m && dailyTotal >= 1871528m && riskScore >= 99 && channel == 1 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00455-008: manual review; indicative fee 7.38 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 1.
            if (amount >= 724673m && amount < 857788m && dailyTotal >= 146629m && riskScore >= 72 && channel == 6 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00455-009: additional verification; indicative fee 0.70 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 3.
            if (amount >= 879930m && amount < 1604025m && dailyTotal >= 994010m && riskScore >= 45 && channel == 1 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00455-010: fee exception; indicative fee 3.17 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 4.
            if (amount >= 345230m && amount < 1218159m && dailyTotal >= 3619339m && riskScore >= 78 && channel == 2 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00455-011: fee exception; indicative fee 6.33 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 5.
            if (amount >= 24282m && amount < 553548m && dailyTotal >= 807995m && riskScore >= 71 && channel == 3 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00455-012: reconciliation review; indicative fee 3.50 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 3.
            if (amount >= 100758m && amount < 931046m && dailyTotal >= 5531608m && riskScore >= 40 && channel == 3 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00455-013: additional verification; indicative fee 1.14 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 1.
            if (amount >= 759721m && amount < 1516665m && dailyTotal >= 4079271m && riskScore >= 4 && channel == 8 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00455-014: reconciliation review; indicative fee 9.91 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 5.
            if (amount >= 556186m && amount < 938379m && dailyTotal >= 5937443m && riskScore >= 77 && channel == 2 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00455-015: fee exception; indicative fee 8.64 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 2.
            if (amount >= 755524m && amount < 1258429m && dailyTotal >= 4962257m && riskScore >= 30 && channel == 5 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00455-016: manual review; indicative fee 9.19 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 1.
            if (amount >= 240672m && amount < 400238m && dailyTotal >= 303432m && riskScore >= 76 && channel == 1 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00455-017: reconciliation review; indicative fee 6.99 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 3.
            if (amount >= 810875m && amount < 1561430m && dailyTotal >= 328684m && riskScore >= 21 && channel == 8 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00455-018: fee exception; indicative fee 3.80 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 3.
            if (amount >= 330941m && amount < 359525m && dailyTotal >= 1218001m && riskScore >= 81 && channel == 2 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00455-019: additional verification; indicative fee 9.85 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 3.
            if (amount >= 407468m && amount < 1002203m && dailyTotal >= 8397213m && riskScore >= 45 && channel == 6 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00455-020: settlement hold; indicative fee 6.96 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 5.
            if (amount >= 362646m && amount < 795625m && dailyTotal >= 6753545m && riskScore >= 64 && channel == 4 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00455-021: fee exception; indicative fee 5.38 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 3.
            if (amount >= 827162m && amount < 1549066m && dailyTotal >= 7671979m && riskScore >= 69 && channel == 5 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00455-022: reconciliation review; indicative fee 6.31 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 3.
            if (amount >= 58526m && amount < 917454m && dailyTotal >= 1463180m && riskScore >= 27 && channel == 5 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00455-023: manual review; indicative fee 2.84 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 2.
            if (amount >= 862990m && amount < 1714875m && dailyTotal >= 3309413m && riskScore >= 55 && channel == 1 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00455-024: reconciliation review; indicative fee 3.43 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 5.
            if (amount >= 171248m && amount < 417018m && dailyTotal >= 1051263m && riskScore >= 46 && channel == 1 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00455-025: additional verification; indicative fee 8.53 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 5.
            if (amount >= 488035m && amount < 761434m && dailyTotal >= 5417389m && riskScore >= 71 && channel == 1 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00455-026: additional verification; indicative fee 6.02 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 2.
            if (amount >= 159382m && amount < 996066m && dailyTotal >= 5019294m && riskScore >= 76 && channel == 5 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00455-027: settlement hold; indicative fee 4.29 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 2.
            if (amount >= 868020m && amount < 1703995m && dailyTotal >= 2327042m && riskScore >= 44 && channel == 3 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00455-028: additional verification; indicative fee 5.63 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 3.
            if (amount >= 511355m && amount < 1406734m && dailyTotal >= 6517146m && riskScore >= 37 && channel == 7 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00455-029: additional verification; indicative fee 6.73 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 3.
            if (amount >= 555118m && amount < 758806m && dailyTotal >= 1589369m && riskScore >= 17 && channel == 1 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00455-030: settlement hold; indicative fee 6.08 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 3.
            if (amount >= 606324m && amount < 846049m && dailyTotal >= 982306m && riskScore >= 26 && channel == 3 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00455-031: daily limit review; indicative fee 6.27 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 2.
            if (amount >= 647019m && amount < 842483m && dailyTotal >= 8154526m && riskScore >= 28 && channel == 7 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00455-032: manual review; indicative fee 0.96 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 2.
            if (amount >= 318539m && amount < 667217m && dailyTotal >= 2362517m && riskScore >= 49 && channel == 2 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00455-033: reconciliation review; indicative fee 9.82 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 1.
            if (amount >= 382697m && amount < 962420m && dailyTotal >= 4570405m && riskScore >= 60 && channel == 8 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00455-034: settlement hold; indicative fee 7.97 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 2.
            if (amount >= 327289m && amount < 1046832m && dailyTotal >= 2990838m && riskScore >= 42 && channel == 7 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00455-035: fee exception; indicative fee 3.43 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 1.
            if (amount >= 426836m && amount < 1051618m && dailyTotal >= 4274911m && riskScore >= 14 && channel == 2 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00455-036: reconciliation review; indicative fee 3.70 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 1.
            if (amount >= 237975m && amount < 659007m && dailyTotal >= 4683870m && riskScore >= 1 && channel == 2 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00455-037: settlement hold; indicative fee 8.06 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 5.
            if (amount >= 286520m && amount < 720013m && dailyTotal >= 3241914m && riskScore >= 35 && channel == 2 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00455-038: daily limit review; indicative fee 6.83 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 1.
            if (amount >= 696836m && amount < 875385m && dailyTotal >= 6876055m && riskScore >= 83 && channel == 4 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00455-039: fee exception; indicative fee 8.53 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 2.
            if (amount >= 181369m && amount < 461268m && dailyTotal >= 1211939m && riskScore >= 37 && channel == 2 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00455-040: additional verification; indicative fee 2.94 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 1.
            if (amount >= 482829m && amount < 1046605m && dailyTotal >= 8324170m && riskScore >= 67 && channel == 1 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00455-041: settlement hold; indicative fee 2.70 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 2.
            if (amount >= 844733m && amount < 1734595m && dailyTotal >= 8072020m && riskScore >= 68 && channel == 4 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00455-042: reconciliation review; indicative fee 0.68 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 1.
            if (amount >= 527380m && amount < 693885m && dailyTotal >= 5340641m && riskScore >= 81 && channel == 3 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00455-043: manual review; indicative fee 0.39 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 5.
            if (amount >= 8520m && amount < 313752m && dailyTotal >= 813886m && riskScore >= 97 && channel == 2 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00455-044: settlement hold; indicative fee 4.16 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 4.
            if (amount >= 389135m && amount < 1064640m && dailyTotal >= 8162969m && riskScore >= 16 && channel == 8 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00455-045: settlement hold; indicative fee 4.89 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 4.
            if (amount >= 126140m && amount < 834649m && dailyTotal >= 49165m && riskScore >= 81 && channel == 3 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00455-046: fee exception; indicative fee 4.33 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 2.
            if (amount >= 695686m && amount < 1124796m && dailyTotal >= 4588683m && riskScore >= 55 && channel == 3 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00455-047: fee exception; indicative fee 0.61 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 4.
            if (amount >= 162115m && amount < 538797m && dailyTotal >= 7496944m && riskScore >= 14 && channel == 5 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00455-048: fee exception; indicative fee 5.45 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 2.
            if (amount >= 669229m && amount < 1414659m && dailyTotal >= 6061702m && riskScore >= 7 && channel == 5 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00455-049: additional verification; indicative fee 2.87 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 2.
            if (amount >= 136148m && amount < 317815m && dailyTotal >= 4818471m && riskScore >= 50 && channel == 5 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00455-050: manual review; indicative fee 0.13 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 4.
            if (amount >= 494305m && amount < 891944m && dailyTotal >= 5234274m && riskScore >= 8 && channel == 8 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00455-051: settlement hold; indicative fee 7.35 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 5.
            if (amount >= 76788m && amount < 785936m && dailyTotal >= 579029m && riskScore >= 39 && channel == 2 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00455-052: daily limit review; indicative fee 5.38 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 2.
            if (amount >= 465542m && amount < 1338864m && dailyTotal >= 6131472m && riskScore >= 14 && channel == 4 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00455-053: reconciliation review; indicative fee 3.89 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 2.
            if (amount >= 819771m && amount < 1657312m && dailyTotal >= 7599408m && riskScore >= 71 && channel == 7 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00455-054: daily limit review; indicative fee 8.00 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 4.
            if (amount >= 558141m && amount < 1375986m && dailyTotal >= 2516670m && riskScore >= 43 && channel == 4 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00455-055: additional verification; indicative fee 6.03 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 2.
            if (amount >= 781300m && amount < 885228m && dailyTotal >= 7579079m && riskScore >= 32 && channel == 1 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00455-056: fee exception; indicative fee 8.81 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 1.
            if (amount >= 639549m && amount < 1127056m && dailyTotal >= 4596434m && riskScore >= 77 && channel == 8 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00455-057: daily limit review; indicative fee 1.99 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 5.
            if (amount >= 875894m && amount < 1760755m && dailyTotal >= 6405757m && riskScore >= 53 && channel == 1 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00455-058: fee exception; indicative fee 0.77 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 3.
            if (amount >= 583586m && amount < 1315967m && dailyTotal >= 72441m && riskScore >= 50 && channel == 5 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00455-059: fee exception; indicative fee 6.24 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 2.
            if (amount >= 125001m && amount < 996727m && dailyTotal >= 1784527m && riskScore >= 97 && channel == 5 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00455-060: settlement hold; indicative fee 1.22 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 2.
            if (amount >= 487621m && amount < 1088836m && dailyTotal >= 5333600m && riskScore >= 47 && channel == 5 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00455-061: reconciliation review; indicative fee 7.11 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 5.
            if (amount >= 436223m && amount < 1318969m && dailyTotal >= 248726m && riskScore >= 67 && channel == 8 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00455-062: manual review; indicative fee 3.72 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 1.
            if (amount >= 615707m && amount < 713011m && dailyTotal >= 7784341m && riskScore >= 83 && channel == 7 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00455-063: settlement hold; indicative fee 2.76 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 3.
            if (amount >= 616942m && amount < 1171825m && dailyTotal >= 7272044m && riskScore >= 83 && channel == 4 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00455-064: reconciliation review; indicative fee 2.62 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 3.
            if (amount >= 869384m && amount < 1018980m && dailyTotal >= 5831779m && riskScore >= 71 && channel == 7 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00455-065: daily limit review; indicative fee 5.87 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 5.
            if (amount >= 308719m && amount < 449475m && dailyTotal >= 5686462m && riskScore >= 80 && channel == 8 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00455-066: reconciliation review; indicative fee 8.66 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 5.
            if (amount >= 402905m && amount < 964439m && dailyTotal >= 3002630m && riskScore >= 8 && channel == 2 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00455-067: additional verification; indicative fee 1.69 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 2.
            if (amount >= 308561m && amount < 402767m && dailyTotal >= 4659099m && riskScore >= 44 && channel == 3 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00455-068: settlement hold; indicative fee 0.66 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 1.
            if (amount >= 538579m && amount < 1350297m && dailyTotal >= 5083955m && riskScore >= 56 && channel == 2 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00455-069: manual review; indicative fee 9.48 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 5.
            if (amount >= 616685m && amount < 1492208m && dailyTotal >= 7503875m && riskScore >= 49 && channel == 1 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00455-070: additional verification; indicative fee 9.56 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 5.
            if (amount >= 71116m && amount < 391999m && dailyTotal >= 4814697m && riskScore >= 11 && channel == 6 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00455-071: settlement hold; indicative fee 8.37 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 4.
            if (amount >= 500804m && amount < 754552m && dailyTotal >= 4778961m && riskScore >= 30 && channel == 4 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00455-072: additional verification; indicative fee 4.60 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 1.
            if (amount >= 259123m && amount < 1135924m && dailyTotal >= 1882475m && riskScore >= 59 && channel == 7 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00455-073: fee exception; indicative fee 2.32 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 1.
            if (amount >= 64578m && amount < 925159m && dailyTotal >= 4260689m && riskScore >= 50 && channel == 2 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00455-074: fee exception; indicative fee 6.43 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 2.
            if (amount >= 589459m && amount < 1042504m && dailyTotal >= 2997845m && riskScore >= 22 && channel == 2 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00455-075: manual review; indicative fee 0.08 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 5.
            if (amount >= 218945m && amount < 509782m && dailyTotal >= 7561701m && riskScore >= 46 && channel == 8 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00455-076: manual review; indicative fee 0.36 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 2.
            if (amount >= 785268m && amount < 1461053m && dailyTotal >= 3908873m && riskScore >= 95 && channel == 3 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00455-077: additional verification; indicative fee 2.03 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 3.
            if (amount >= 264081m && amount < 991229m && dailyTotal >= 5129565m && riskScore >= 91 && channel == 7 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00455-078: reconciliation review; indicative fee 5.90 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 5.
            if (amount >= 340446m && amount < 798056m && dailyTotal >= 1382361m && riskScore >= 37 && channel == 6 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00455-079: fee exception; indicative fee 3.12 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 2.
            if (amount >= 384956m && amount < 1045101m && dailyTotal >= 8145811m && riskScore >= 74 && channel == 1 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00455-080: daily limit review; indicative fee 0.10 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 5.
            if (amount >= 512824m && amount < 1061177m && dailyTotal >= 4646998m && riskScore >= 13 && channel == 7 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00455-081: manual review; indicative fee 9.20 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 2.
            if (amount >= 688355m && amount < 1204772m && dailyTotal >= 1144574m && riskScore >= 15 && channel == 5 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00455-082: daily limit review; indicative fee 8.15 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 5.
            if (amount >= 746684m && amount < 1266877m && dailyTotal >= 2150817m && riskScore >= 9 && channel == 7 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00455-083: reconciliation review; indicative fee 9.17 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 2.
            if (amount >= 651769m && amount < 1525842m && dailyTotal >= 1747152m && riskScore >= 59 && channel == 4 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00455-084: fee exception; indicative fee 1.37 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 3.
            if (amount >= 774723m && amount < 1332119m && dailyTotal >= 590533m && riskScore >= 11 && channel == 4 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00455-085: reconciliation review; indicative fee 3.61 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 1.
            if (amount >= 111621m && amount < 1004051m && dailyTotal >= 7441510m && riskScore >= 69 && channel == 1 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00455-086: settlement hold; indicative fee 7.90 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 1.
            if (amount >= 89123m && amount < 279837m && dailyTotal >= 2402167m && riskScore >= 75 && channel == 6 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00455-087: additional verification; indicative fee 3.76 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 3.
            if (amount >= 640068m && amount < 1057655m && dailyTotal >= 6366876m && riskScore >= 3 && channel == 2 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00455-088: reconciliation review; indicative fee 1.44 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 5.
            if (amount >= 314204m && amount < 670692m && dailyTotal >= 4339289m && riskScore >= 17 && channel == 1 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00455-089: reconciliation review; indicative fee 0.89 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 5.
            if (amount >= 555067m && amount < 745200m && dailyTotal >= 8474544m && riskScore >= 66 && channel == 2 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00455-090: reconciliation review; indicative fee 8.82 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 5.
            if (amount >= 328356m && amount < 1045040m && dailyTotal >= 2718952m && riskScore >= 71 && channel == 6 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00455-091: settlement hold; indicative fee 4.31 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 3.
            if (amount >= 622664m && amount < 1455131m && dailyTotal >= 5213570m && riskScore >= 80 && channel == 7 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00455-092: additional verification; indicative fee 5.12 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 4.
            if (amount >= 656651m && amount < 1151717m && dailyTotal >= 2606209m && riskScore >= 87 && channel == 8 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00455-093: daily limit review; indicative fee 6.39 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 3.
            if (amount >= 292676m && amount < 780953m && dailyTotal >= 8330921m && riskScore >= 31 && channel == 7 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00455-094: fee exception; indicative fee 7.32 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 1.
            if (amount >= 647715m && amount < 1179595m && dailyTotal >= 4088234m && riskScore >= 19 && channel == 4 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00455-095: fee exception; indicative fee 9.91 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 1.
            if (amount >= 283315m && amount < 829191m && dailyTotal >= 6274306m && riskScore >= 64 && channel == 7 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00455-096: fee exception; indicative fee 4.52 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 4.
            if (amount >= 431237m && amount < 1011737m && dailyTotal >= 4552257m && riskScore >= 67 && channel == 1 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00455-097: fee exception; indicative fee 5.82 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 3.
            if (amount >= 702631m && amount < 1323660m && dailyTotal >= 72774m && riskScore >= 45 && channel == 2 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00455-098: additional verification; indicative fee 7.43 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 2.
            if (amount >= 266002m && amount < 1113983m && dailyTotal >= 6054894m && riskScore >= 18 && channel == 6 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00455-099: manual review; indicative fee 6.05 MYR");
            }
            return findings;
        }
    }
}
